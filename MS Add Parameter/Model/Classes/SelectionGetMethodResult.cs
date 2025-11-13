using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teigha.DatabaseServices;

namespace MS_Add_Parameter.Model.Classes
{
    /// <summary>
    /// Класс обертка для предоставления результата из методов класса nCAD_Manager
    /// </summary>
    public record SelectionGetMethodResult(List<ObjectId> ObjectIds, bool IsSuccess);
}
