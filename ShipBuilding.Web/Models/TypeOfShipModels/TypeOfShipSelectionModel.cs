namespace ShipBuilding.Web.Models.TypeOfShipModels
{
    public class TypeOfShipSelectionModel
    {
        public TypeOfShipSelectionModel(
            TypeOfShipsFilter filter,
            IEnumerable<TypeOfShipBrowsingModel> data,
            bool? expandAll = null)
        {
            Filter    = filter;
            ExpandAll = expandAll;

            IsFiltered = !string.IsNullOrWhiteSpace(filter.Name)
                      || !string.IsNullOrWhiteSpace(filter.TypeCode);

            ApplyFilter(data);
            TreeData = BuildTree(data.ToLookup(e => e.ParentId), parentId: null, depth: 0);
        }

        public TypeOfShipsFilter Filter { get; }

        public IReadOnlyList<TypeOfShipBrowsingModel> TreeData { get; }

        public IEnumerable<TypeOfShipBrowsingModel> FilteredData { get; private set; } = [];

        public bool IsFiltered { get; }

        public bool? ExpandAll { get; }

        private void ApplyFilter(IEnumerable<TypeOfShipBrowsingModel> data)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Name))
                data = data.Where(e => e.Name?.Contains(Filter.Name.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(Filter.TypeCode))
                data = data.Where(e => e.TypeCode?.Contains(Filter.TypeCode.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);

            FilteredData = data.OrderBy(e => e.Name);
        }

        // Дерево від коренів (ParentId == null) за назвою; типи, недосяжні від кореня, не потрапляють у дерево
        private static List<TypeOfShipBrowsingModel> BuildTree(
            ILookup<int?, TypeOfShipBrowsingModel> byParentId, int? parentId, int depth)
        {
            var nodes = byParentId[parentId].OrderBy(e => e.Name).ToList();
            foreach (var node in nodes)
            {
                node.Depth    = depth;
                node.Children = BuildTree(byParentId, node.Id, depth + 1);
            }
            return nodes;
        }
    }
}
