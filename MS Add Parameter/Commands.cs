using Teigha.Runtime;
using MS_Add_Parameter.Model;
using MS_Add_Parameter.View;
using NLog;
using MS_Add_Parameter.Logger;
using Teigha.DatabaseServices;
using HostMgd.EditorInput;
using MS_Add_Parameter.Custom;
using System.Runtime.InteropServices;
using System.Text.Json;
using HostMgd.ApplicationServices;
using Application = HostMgd.ApplicationServices.Application;
using Teigha.BoundaryRepresentation;
using System.Windows.Controls;
using System.Windows.Forms.Design;
using NLog.Config;
using NLog.Targets;
using System.IO;

namespace MS_Add_Parameter
{
    public static class Commands
    {
        private static ILogger Logger;

        [CommandMethod("Add_Test_Parameter_To_Objects")]
        public static void AddTestParameterToObjects()
        {
            try
            {
                // инициализируем логгер
                Logger = SetupNLog();

                Logger.Info("Начало работы");

                // список Id для выбранных объектов
                List<ObjectId> objectIds;

                // имя параметра
                var parameterName = "CS_test";

                // получаем активный документ
                var doc = Application.DocumentManager.MdiActiveDocument;

                // создаем экземпляр менеджера работы с nanoCAD
                var ncad_manager = new nCAD_Manager(Logger);

                // пробуем два метода для получения выбранных
                // или попробовать взять уже выбранные
                // или запросить у пользователя выбрать объекты

                if (ncad_manager.GetObjectIdsFromSelectImplied(doc) is { IsSuccess: true} result1)
                {
                    objectIds = result1.ObjectIds;
                }
                else if(ncad_manager.GetObjectIdsFromGetSelection(doc) is { IsSuccess: true } result2)
                {
                    objectIds = result2.ObjectIds;
                }
                else
                {
                    Logger.Info("Процесс прерван. Завершение программы");
                    return;
                }

                // если ничего не получили, то завершаем программу
                if (objectIds.Count == 0)
                {
                    Logger.Info("Объекты не были выбраны!");
                    return;
                }

                // открываем диалоговое окно и получаем результат выбора пользователя (нажал выполнить или закрыл окно)
                var window = new AddParameterWindow(objectIds.Count, parameterName);
                bool? result = window.ShowDialog();

                if(result == true)
                {
                    Logger.Info("Пользователь подтвердил действие");

                    // создаем экземпляр менеджера работы с Model Studio
                    var ms_com_manager = new MS_COM_Manager(Logger);

                    // добавляем параметр к объектам
                    ms_com_manager.AddParameterToObjects(objectIds, parameterName);

                    var answer = "Параметр добавлен к объектам";

                    Logger.Info(answer);
                    MessageBox.Show(answer, "Успешно!", MessageBoxButtons.OK);
                }
                else
                {
                    Logger.Info("Действие отменено");
                }

            }
            catch (System.Exception ex)
            {
                Logger.Error(ex, "Фатальная ошибка!");
            }
        }


        /// <summary>
        /// Инициализация NLog
        /// </summary>
        /// <returns>Объект логгера</returns>
        private static NLog.Logger SetupNLog()
        {
            var config = new LoggingConfiguration();

            // таргет на вывод в консоль nanoCAD
            var nanoCadTarget = new NanoCAD_NLog_Target();

            // таргет на файл во временной папке
            var fileTarget = new FileTarget("logfile")
            {
                FileName = Path.Combine(Path.GetTempPath(), "ms_test_log.txt"),
                Layout = "${longdate} [${level}] ${message}"
            };

            // добавляем таргеты
            config.AddTarget(fileTarget);
            config.AddTarget("ncad", nanoCadTarget);

            // добавляем правила
            config.AddRule(LogLevel.Info, LogLevel.Info, nanoCadTarget); 
            config.AddRule(LogLevel.Error, LogLevel.Error, nanoCadTarget);
            config.AddRule(LogLevel.Info, LogLevel.Info, fileTarget);
            config.AddRule(LogLevel.Error, LogLevel.Error, fileTarget);

            LogManager.Configuration = config;

            var logger = LogManager.GetCurrentClassLogger();

            logger.Info("Инициализация логгера");

            return logger;
        }

    }
}
