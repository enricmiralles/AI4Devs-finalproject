using MediatR;

namespace IrregularVerbs.Application.Interfaces;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
