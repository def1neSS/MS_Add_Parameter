using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teigha.DatabaseServices;
using Teigha.Runtime;

namespace MS_Add_Parameter
{
    public class App : IExtensionApplication
    {
        // была идея прописать инициализацию логгера здесь
        // но nanoCAD входит в бесконечный цикл
        public void Initialize()
        {

        }


        public void Terminate()
        {
            
        }


    }
}
