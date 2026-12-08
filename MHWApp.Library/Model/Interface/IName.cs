using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHWApp.Library.Model.Interface
{
    /// <summary>
    /// IName interface is needed, if the model should work with the generic post endpoint
    /// </summary>
    public interface IName
    {
        string Name { get; set; }
    }
}