#nullable enable
using System;
using System.IO;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>Factory for wrapping response instances supplied by ASP.NET Core.</summary>
    internal sealed class HttpResponseFactory
    {
        public HttpResponse Wrap(Microsoft.AspNetCore.Http.HttpResponse response)
            => HttpResponse.Wrap(response);

        public HttpResponse Wrap(Microsoft.AspNetCore.Http.HttpContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            return HttpResponse.Wrap(context.Response);
        }
    }
}

