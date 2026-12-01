using Common.Types;

namespace ShipBuilding.Web.Models.ShipModels
{
    public class ShipsSortingInfo
    {
        public SortingOrder NameOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder RegistrationNumberOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder LaunchDateOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder ShipyardNameOrder { get; set; } = SortingOrder.Ascending;
        public SortingOrder TypeOfShipNameOrder { get; set; } = SortingOrder.Ascending;
    }

    public class ShipSelectionModel
    {
        public ShipSelectionModel(ShipsFilter filter, ShipsSortingInfo sortingInfo,
            IEnumerable<ShipBrowsingModel> data, string? sortFieldName)
        {
            Filter = filter;
            SortingInfo = sortingInfo;
            ApplyFilter(data);
            ApplySorting(sortFieldName);
        }

        public ShipsFilter Filter { get; }
        public ShipsSortingInfo SortingInfo { get; }
        public IEnumerable<ShipBrowsingModel> FilteredData { get; private set; } = [];

        private void ApplyFilter(IEnumerable<ShipBrowsingModel> data)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Name))
                data = data.Where(e => e.Name?.Contains(Filter.Name.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(Filter.RegistrationNumber))
                data = data.Where(e => e.RegistrationNumber?.Contains(Filter.RegistrationNumber.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (Filter.LaunchDateMin.HasValue)
                data = data.Where(e => e.LaunchDate >= Filter.LaunchDateMin.Value);
            if (Filter.LaunchDateMax.HasValue)
                data = data.Where(e => e.LaunchDate <= Filter.LaunchDateMax.Value);
            if (!string.IsNullOrWhiteSpace(Filter.ShipyardName))
                data = data.Where(e => e.ShipyardName?.Contains(Filter.ShipyardName.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);
            if (!string.IsNullOrWhiteSpace(Filter.TypeOfShipName))
                data = data.Where(e => e.TypeOfShipName?.Contains(Filter.TypeOfShipName.Trim(),
                    StringComparison.OrdinalIgnoreCase) == true);

            FilteredData = data.OrderBy(e => e.Name);
        }

        private void ApplySorting(string? sortFieldName)
        {
            switch (sortFieldName)
            {
                case nameof(ShipBrowsingModel.Name):
                    SortingInfo.NameOrder = Sort(e => e.Name, SortingInfo.NameOrder);
                    break;
                case nameof(ShipBrowsingModel.RegistrationNumber):
                    SortingInfo.RegistrationNumberOrder = Sort(e => e.RegistrationNumber, SortingInfo.RegistrationNumberOrder);
                    break;
                case nameof(ShipBrowsingModel.LaunchDate):
                    SortingInfo.LaunchDateOrder = Sort(e => e.LaunchDate, SortingInfo.LaunchDateOrder);
                    break;
                case nameof(ShipBrowsingModel.ShipyardName):
                    SortingInfo.ShipyardNameOrder = Sort(e => e.ShipyardName, SortingInfo.ShipyardNameOrder);
                    break;
                case nameof(ShipBrowsingModel.TypeOfShipName):
                    SortingInfo.TypeOfShipNameOrder = Sort(e => e.TypeOfShipName, SortingInfo.TypeOfShipNameOrder);
                    break;
            }
        }

        // Сортує в заданому порядку і повертає порядок для наступного натискання на заголовок
        private SortingOrder Sort<TKey>(Func<ShipBrowsingModel, TKey> key, SortingOrder order)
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
