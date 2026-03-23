using EcommerceAPI.Models;
using System.Threading.Tasks;

namespace EcommerceAPI.Repositories.Interface
{
    public interface ICouponRepository
    {
        Task<Coupon?> GetByCodeAsync(string code); 
    }
}