using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWinUIUtilities.Navigation
{
    public interface INavigationGuard
    {
        Task<bool> CanLeaveAsync();
    }
}
