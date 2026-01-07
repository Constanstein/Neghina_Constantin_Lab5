using Neghina_Constantin_Lab5.Models;
using System.Threading.Tasks;

namespace Neghina_Constantin_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
