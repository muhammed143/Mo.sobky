
using System.Collections.Generic;

using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;

namespace MyFirstRevitAddin
{
    [Transaction(TransactionMode.Manual)]
    public class SelectAllCableTrays : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uidoc =
                commandData.Application.ActiveUIDocument;

            Document doc = uidoc.Document;

            // Collect Cable Trays in the active view
            ICollection<ElementId> trayIds =
                new FilteredElementCollector(doc, doc.ActiveView.Id)
                .OfCategory(BuiltInCategory.OST_CableTray)
                .WhereElementIsNotElementType()
                .ToElementIds();

            // Check if any Cable Trays exist
            if (trayIds.Count == 0)
            {
                TaskDialog.Show(
                    "Cable Tray Selector",
                    "No Cable Trays found in the active view."
                );

                return Result.Succeeded;
            }

            // Select all collected Cable Trays
            uidoc.Selection.SetElementIds(trayIds);

            // Display result
            TaskDialog.Show(
                "Cable Tray Selector",
                "Selected Cable Trays: " + trayIds.Count
            );

            return Result.Succeeded;
        }
    }
}
