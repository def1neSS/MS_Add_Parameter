namespace Installer_AddParameterPlugin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? nCAD_Version = args.Length > 0 ? args[0] : null;

            var nCAD_Path = nCAD_Version is null ? Get_nCAD_AppData_Path_By_LastVersion() : Get_nCAD_AppData_Path_By_Version(nCAD_Version);

            if (nCAD_Path == null)
            {
                Console.WriteLine("Установка прервана!\nНе удалось найти папку nanoCAD");
                Console.ReadKey();
                return;
            }




        }

        private static string? Get_nCAD_AppData_Path_By_Version(string version) =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Nanosoft", $"nanoCAD x64 {version}", "Config"
                );

        private static string? Get_nCAD_AppData_Path_By_LastVersion()
        {
            var nanosoftPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Nanosoft");
            var version = Directory.GetDirectories(nanosoftPath).Where(d => d.Contains("nanoCAD x64")).Order().Last().Split(" ").Last();

            return Get_nCAD_AppData_Path_By_Version(version);
        }
    }
}
