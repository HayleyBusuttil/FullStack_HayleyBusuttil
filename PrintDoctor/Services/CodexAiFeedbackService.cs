using System.Diagnostics;

namespace PrintDoctor.Services
{
    /// <summary>
    /// Gets AI feedback on a print photo by running the Codex CLI on this machine.
    /// Implements IAiFeedbackService, so the controller doesn't know or care that
    /// Codex is used
    /// </summary>
    public class CodexAiFeedbackService : IAiFeedbackService
    {
        private IConfiguration configuration;

        // IConfiguration is injected so we can read "Codex:Path" from appsettings.json
        public CodexAiFeedbackService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        /// <summary>
        /// Sends the image and a 3D-printing prompt to Codex and returns its answer (JSON text).
        /// </summary>
        /// <param name="imagePath">Path to a temporary copy of the uploaded image.</param>
        /// <param name="filament">Optional filament type, e.g. "PLA", to tailor the advice.</param>
        /// <param name="printerInfo">Optional printer model and nozzle size.</param>
        /// <exception cref="AiUnavailableException">Codex is missing, failed, timed out or gave no answer.</exception>
        public async Task<string> AnalyseAsync(string imagePath, string? filament, string? printerInfo)
        {
            // 1. BUILD THE PROMPT
            // Filament and printer are only added if the user gave them.
            // We ask for strict JSON so FeedbackParser can turn it into feedback cards.
            var prompt =
                "You are a 3D printing expert helping a beginner. Look at the attached photo of an FDM print. " +
                (string.IsNullOrEmpty(filament) ? "" : $"Filament: {filament}. ") +
                (string.IsNullOrEmpty(printerInfo) ? "" : $"Printer: {printerInfo}. ") +
                "Identify the main defect (e.g. stringing, warping, layer shift, under-extrusion, spaghetti, " +
                "elephant's foot, poor bed adhesion, or 'No obvious defect'). " +
                "Write the defect name in Title Case, e.g. \"Stringing\" or \"Layer Shift\". " +
                "Reply with ONLY a JSON object, no markdown, in this exact shape: " +
                "{\"defect\": string, \"whatICanSee\": string, \"whyItHappens\": string, " +
                "\"fixes\": [string], \"confidence\": \"Low\" | \"Medium\" | \"High\"}. " +
                "Give 2 or 3 fixes with concrete slicer or printer values. " +
                "If the photo is not a 3D print, set defect to \"Not a 3D print\" and explain in whatICanSee.";

            // 2. PREPARE THE COMMANd
            var outputFile = Path.GetTempFileName();

            // Full path to codex.exe from appsettings.json; falls back to "codex" on the PATH.
            var codexPath = configuration["Codex:Path"] ?? "codex";

            var startInfo = new ProcessStartInfo(codexPath)
            {
                RedirectStandardInput = true,    
                RedirectStandardOutput = true, 
                RedirectStandardError = true,    
                UseShellExecute = false,         
                WorkingDirectory = Path.GetTempPath()   
            };


            //   exec                   -> run once, non-interactively
            //   --skip-git-repo-check  -> allow running outside a Git folder
            //   --ephemeral            -> don't save a Codex session history file
            //   --sandbox read-only    -> Codex may look but can't change files on the laptop
            //   -o <file>              -> write the final answer to outputFile
            //   --image <file>         -> attach the uploaded photo
            // The prompt itself is NOT an argument: it is sent on stdin (below),
            // which avoids problems with quotes and special characters.
            foreach (var arg in new[] { "exec", "--skip-git-repo-check", "--ephemeral",
                                        "--sandbox", "read-only",
                                        "-o", outputFile, "--image", imagePath })
                startInfo.ArgumentList.Add(arg);

            Process? process = null;
            try
            {
                // 3. START CODEX AND SEND THE PROMPT
                process = Process.Start(startInfo)!;
                await process.StandardInput.WriteAsync(prompt);
                process.StandardInput.Close();  

                var stdout = process.StandardOutput.ReadToEndAsync();
                var stderr = process.StandardError.ReadToEndAsync();

                // 4. WAIT, BUT NOT FOREVER
                // If Codex takes longer than 120 seconds, WaitForExitAsync throws.
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
                await process.WaitForExitAsync(timeout.Token);

                // 5. CHECK THE RESULT
                if (process.ExitCode != 0)
                    throw new AiUnavailableException((await stderr).Trim());

                var result = (await File.ReadAllTextAsync(outputFile)).Trim();
                if (string.IsNullOrEmpty(result))
                    throw new AiUnavailableException("Codex returned an empty answer.");

                return result;   // JSON text, saved to the database by the controller
            }
            catch (AiUnavailableException)
            {
                throw;   // already the right type - pass it straight up
            }
            catch (OperationCanceledException)
            {
                // Timed out: stop Codex so it doesn't keep running in the background
                if (process != null && !process.HasExited)
                    process.Kill(entireProcessTree: true);
                throw new AiUnavailableException("Codex took longer than 120 seconds.");
            }
            catch (Exception ex)
            {
                // Anything else, e.g. codex.exe not found at the configured path.
                // Converted to AiUnavailableException so the controller returns 503.
                throw new AiUnavailableException(ex.Message);
            }
            finally
            {
                // 6. CLEAN UP - always runs, success or failure
                process?.Dispose();
                File.Delete(outputFile);
            }
        }
    }
}