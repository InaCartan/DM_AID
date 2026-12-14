using System;
using System.Collections.Generic;
using System.Text;

namespace DM_Aid.Services.Interfaces
{
    public interface IStartupService
    {
        Task InitializeAsync();
    }
}
