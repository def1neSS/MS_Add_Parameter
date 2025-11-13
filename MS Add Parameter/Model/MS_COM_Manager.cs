using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Teigha.DatabaseServices;
using System.Text;
using System.Threading.Tasks;
using MS_Add_Parameter.Custom;
using MS_Add_Parameter.Logger;

namespace MS_Add_Parameter.Model
{
    /// <summary>
    /// Менеджер для работы с MS
    /// </summary>
    public class MS_COM_Manager
    {
        ILogger logger;
        public MS_COM_Manager(ILogger _logger) => logger = _logger;

        /// <summary>
        /// Добавление параметра к списку объектов
        /// </summary>
        /// <param name="list"></param>
        public void AddParameterToObjects(List<ObjectId> list, string parameterName)
        {
            dynamic nCAD = Marshal2.GetActiveObject("nanoCAD.Application");
            dynamic model = nCAD.ActiveDocument.ModelSpace;

            // переводим Id к long
            // можно было реализовать по разному
            var longsList = list.Select(x => x.OldIdPtr.ToInt64()).ToList();

            try
            {
                // проходимся по сущностям в модели
                foreach (dynamic entity in model)
                {
                    string objTypeName = entity.ObjectName;

                    // проверяем, является ли он "выбранным"
                    if (longsList.Contains(Convert.ToInt64(entity.ObjectID)))
                    {
                        // если можем добавить, то это объект MS
                        try
                        {
                            // добавляем имя параметра и рандомное число как значение, к примеру
                            entity.Element.Parameters.SetParameter(parameterName, new Random().Next(100).ToString());
                            var partName = entity.Element.Parameters["PART_NAME"];
                            logger.Info($"Параметр добавлен к объекту {partName} - {objTypeName} ");
                        }
                        // иначе игнорируем
                        catch { /*Не является объектом MS*/ continue; }
                    }
                }
            }
            finally
            {
                // очищаем ресурсы
                Marshal.ReleaseComObject(model);
                Marshal.ReleaseComObject(nCAD);
            }

        }

    }
}
