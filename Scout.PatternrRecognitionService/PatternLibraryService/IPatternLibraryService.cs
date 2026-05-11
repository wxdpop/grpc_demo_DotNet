using Scout.Common.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternrRecognitionService.PatternLibraryService
{
    public interface IPatternLibraryService
    {
        Task<IResponseOutput> GetPatternLibrarysAsync();
        Task<IResponseOutput> AddPatternLibraryAsync(string tagName);


    }
}
