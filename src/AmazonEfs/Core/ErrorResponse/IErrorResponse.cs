using System.Threading;
using System.Threading.Tasks;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
