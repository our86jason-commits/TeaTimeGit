using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeaTimeDemo.Models;

namespace TeaTimeDemo.DataAccess.Repository.IRepository
{
    // 本次修改部分
    public interface IStoreRepository : IRepository<Store>
    {
        void Update(Store obj);    
    }
}
