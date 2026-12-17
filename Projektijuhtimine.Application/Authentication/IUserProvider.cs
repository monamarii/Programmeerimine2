using System;
using System.Collections.Generic;
using System.Text;

namespace Projektijuhtimine.Application.Authentication
{
    public interface IUserProvider
    {
        int? GetUserId();
    }
}
