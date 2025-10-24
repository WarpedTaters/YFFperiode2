
namespace WinFormsApp1
{
    class Settings
    {
        public static int width { get; set; }
        public static int height { get; set; }

        public static string directions= "";

        public Settings()
        {
           width = 16;
           height = 16;
           directions = "right";
        }
    
    }
}
