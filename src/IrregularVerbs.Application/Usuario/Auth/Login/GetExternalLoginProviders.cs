using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace IrregularVerbs.Application.Usuario.Auth.Login
{
    [SinReglasAcceso("Flujo de cuenta anterior a la sesión: lo llaman las páginas de Identity antes de que exista la sesión.")]
    // Sin transacción: solo lee la configuración. ManageNavMenu la envía a la vez que la página de cuenta (render estático, mismo
    // DbContext scoped): si abriera una transacción, la página se uniría a ella y consultaría después de su commit.
    [TransactionLevel(Level = TransactionLevel.None)]
    public sealed record GetExternalLoginProvidersQuery : IQuery<IReadOnlyList<string>>;

    /// <summary>Proveedores externos configurados (ver <see cref="ProveedoresLoginExterno"/>).</summary>
    public sealed class GetExternalLoginProvidersHandler(IConfiguration configuration)
        : IRequestHandler<GetExternalLoginProvidersQuery, IReadOnlyList<string>>
    {
        public Task<IReadOnlyList<string>> Handle(GetExternalLoginProvidersQuery request, CancellationToken cancellationToken)
            => Task.FromResult(ProveedoresLoginExterno.Configurados(configuration));
    }

    

    

}
