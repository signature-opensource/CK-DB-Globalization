using CK.Cris;

namespace CK.IO.Globalization.Commands;

public partial interface IGetCultureQCommand : ICommand<ICulture?>
{
    int CultureId { get; set; }
}
