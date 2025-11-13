using HostMgd.ApplicationServices;
using HostMgd.EditorInput;
using MS_Add_Parameter.Model.Classes;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teigha.DatabaseServices;
using Teigha.Runtime;
using Application = HostMgd.ApplicationServices.Application;

namespace MS_Add_Parameter.Model
{
    /// <summary>
    /// Менеджер работы с nanoCAD
    /// </summary>
    public class nCAD_Manager
    {
        ILogger logger;
        public nCAD_Manager(ILogger _logger) => logger = _logger;

        private SelectionGetMethodResult GetObjectIdsFromSelection(PromptSelectionResult selectionResult, Document doc)
        {
            var db = doc.Database;
            var ed = doc.Editor;

            var objectIds = new List<ObjectId>();

            // если взятие успешно
            if (selectionResult.Status == PromptStatus.OK )
            {
                try
                {
                    // открываем транзакцию, хотя это может быть излишне
                    using (var tr = db.TransactionManager.StartTransaction())
                    {
                        var selectionSet = selectionResult.Value;

                        // собираем Id объектов
                        foreach (SelectedObject selectedObj in selectionSet)
                        {
                            var entity = tr.GetObject(selectedObj.ObjectId, OpenMode.ForRead) as Entity;
                            if (entity != null)
                            {
                                objectIds.Add(entity.Id);
                            }
                        }
                    }
                    logger.Info($"Успешно! Всего объектов: {objectIds.Count}");
                    return new(objectIds, true);
                }
                catch(System.Exception ex)
                {
                    logger.Error(ex, $"Ошибка! Попытка оказалась неудачной.");
                    return new(objectIds, false);
                }

            }
            // иные случаи
            else if (selectionResult.Status == PromptStatus.Error)
            {
                logger.Error($"Попытка оказалась неудачной. Status: {selectionResult.Status}");
            }
            else if (selectionResult.Status == PromptStatus.Cancel)
            {
                logger.Info($"Выбор объектов был отменен");
            }
            else
            {
                logger.Info($" Необработанный сценарий ");
            }
            return new(objectIds, false);
        }

        /// <summary>
        /// Получение списка уже выбранных объектов
        /// </summary>
        /// <param name="doc"></param>
        /// <returns>Список ObjectId объектов</returns>
        public SelectionGetMethodResult GetObjectIdsFromSelectImplied(Document doc)
        {
            logger.Info($"Попытка взятия массива Id выбранных объектов SelectImplied...");
            var selectionResult = doc.Editor.SelectImplied();
            return GetObjectIdsFromSelection(selectionResult, doc);
        }

        /// <summary>
        /// Получение списка выбранных объектов после запроса пользователю
        /// </summary>
        /// <param name="doc"></param>
        /// <returns>Список ObjectId объектов</returns>
        public SelectionGetMethodResult GetObjectIdsFromGetSelection(Document doc)
        {
            logger.Info($"Попытка взятия массива Id выбранных объектов GetSelection...");
            var selectionOpts = new PromptSelectionOptions() { MessageForAdding = "\nВыберите объекты для присвоения параметра: " };
            var selectionResult = doc.Editor.GetSelection(selectionOpts);
            return GetObjectIdsFromSelection(selectionResult,doc);
        }
    }
}
