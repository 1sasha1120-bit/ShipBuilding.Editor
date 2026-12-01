namespace ShipBuilding.Web.Models.TypeOfShipModels
{
    public class TypeOfShipSelectionModel
    {
        public TypeOfShipSelectionModel(
            TypeOfShipsFilter filter,
            IReadOnlyList<TypeOfShipBrowsingModel> treeData,
            IEnumerable<TypeOfShipBrowsingModel> flatData,
            bool? expandAll = null)
        {
            Filter    = filter;
            TreeData  = treeData;
            ExpandAll = expandAll;

            IsFiltered = !string.IsNullOrWhiteSpace(filter.Name)
                      || !string.IsNullOrWhiteSpace(filter.TypeCode);

            FilteredData = IsFiltered ? ApplyFilter(flatData, filter) : flatData;
        }

        public TypeOfShipsFilter Filter { get; }

        public IReadOnlyList<TypeOfShipBrowsingModel> TreeData { get; }

        public IEnumerable<TypeOfShipBrowsingModel> FilteredData { get; }

        public bool IsFiltered { get; }

        public bool? ExpandAll { get; }

        private static IEnumerable<TypeOfShipBrowsingModel> ApplyFilter(
            IEnumerable<TypeOfShipBrowsingModel> data, TypeOfShipsFilter filter)
        {
            if (!string.IsNullOrWhiteSpace(filter.Name))
                data = data.Where(e => e.Name?.Contains(filter.Name.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(filter.TypeCode))
                data = data.Where(e => e.TypeCode?.Contains(filter.TypeCode.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            return data;
        }
    }
}
