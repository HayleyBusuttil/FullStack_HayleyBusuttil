namespace PrintDoctor.Services
{
    public static class CloudinaryUrls
    {
        private static string Transform(string url, string transformation)
            => url.Replace("/upload/", $"/upload/{transformation}/");

        // Square cropped thumbnail for the history list (g_auto = focus on the interesting part)
        public static string Thumbnail(string url) => Transform(url, "c_fill,g_auto,w_120,h_120");

        // Larger, width-limited image for the result page
        public static string Large(string url) => Transform(url, "c_limit,w_700");

        // Sharpen and contrast the image so strings and layer lines stand out
        public static string Inspection(string url) => Transform(url, "c_limit,w_700/e_grayscale/e_sharpen:400/e_contrast:70");
    }
}