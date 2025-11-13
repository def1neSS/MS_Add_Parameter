using HostMgd.ApplicationServices;
using NLog;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application = HostMgd.ApplicationServices.Application;

namespace MS_Add_Parameter.Logger
{
    /// <summary>
    /// Класс таргет для записи NLog в консоль nanoCAD
    /// </summary>
    public class NanoCAD_NLog_Target : Target
    {
        protected override void Write(LogEventInfo logEvent)
        {
            string message = $"[{logEvent.Level}] {logEvent.LoggerName} - {logEvent.Message}";
            try
            {
                Application.DocumentManager.MdiActiveDocument?
                    .Editor?
                    .WriteMessage($"\n{message}");
            }
            catch { /* Игнорируем */ }
        }

    }
}
