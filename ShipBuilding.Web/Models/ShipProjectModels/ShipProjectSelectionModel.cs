using Common.Types;

namespace ShipBuilding.Web.Models.ShipProjectModels
{
    public class ShipProjectsSortingInfo
    {
        public SortingOrder NameOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder ProjectCodeOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder ShipyardNameOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder BudgetOrder { get; set; } = SortingOrder.Ascending;
    }

    public class ShipProjectSelectionModel
    {
        public ShipProjectSelectionModel(ShipProjectsFilter filter, ShipProjectsSortingInfo sortingInfo,
            IEnumerable<ShipProjectBrowsingModel> data, string? sortFieldName)
        {
            Filter = filter;
            SortingInfo = sortingInfo;
            ApplyFilter(data);
            ApplySorting(sortFieldName);
        }

        public ShipProjectsFilter Filter { get; }
        public ShipProjectsSortingInfo SortingInfo { get; }
        public IEnumerable<ShipProjectBrowsingModel> FilteredData { get; private set; } = [];

        private void ApplyFilter(IEnumerable<ShipProjectBrowsingModel> data)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Name))
                data = data.Where(e => e.Name?.Contains(Filter.Name.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(Filter.ProjectCode))
                data = data.Where(e => e.ProjectCode?.Contains(Filter.ProjectCode.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(Filter.ShipyardName))
                data = data.Where(e => e.ShipyardName?.Contains(Filter.ShipyardName.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);

            FilteredData = data.OrderBy(e => e.Name);
        }

        private void ApplySorting(string? sortFieldName)
        {
            switch (sortFieldName)
            {
                case nameof(ShipProjectBrowsingModel.Name):
                    SortingInfo.NameOrder = Sort(e => e.Name, SortingInfo.NameOrder);
                    break;
                case nameof(ShipProjectBrowsingModel.ProjectCode):
                    SortingInfo.ProjectCodeOrder = Sort(e => e.ProjectCode, SortingInfo.ProjectCodeOrder);
                    break;
                case nameof(ShipProjectBrowsingModel.ShipyardName):
                    SortingInfo.ShipyardNameOrder = Sort(e => e.ShipyardName, SortingInfo.ShipyardNameOrder);
                    break;
                case nameof(ShipProjectBrowsingModel.Budget):
                    SortingInfo.BudgetOrder = Sort(e => e.Budget, SortingInfo.BudgetOrder);
                    break;
            }
        }

        // Сортує в заданому порядку і повертає порядок для наступного натискання на заголовок
        private SortingOrder Sort<TKey>(Func<ShipProjectBrowsingModel, TKey> key, SortingOrder order)
        {
            if (order == SortingOrder.Ascending)
            {
                FilteredData = FilteredData.OrderBy(key);
                return SortingOrder.Descending;
            }
            FilteredData = FilteredData.OrderByDescending(key);
            return SortingOrder.Ascending;
        }
    }
}
