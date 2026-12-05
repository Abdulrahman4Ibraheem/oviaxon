#nullable enable
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace OVIAXON.Infrastructure.Services.Network
{
    /// <summary>Factory for wrapping live request contexts or creating a synthetic DefaultHttpContext for tests.</summary>
    internal sealed class HttpContextFactory
    {
        public HttpContext Wrap(Microsoft.AspNetCore.Http.HttpContext context)
            => HttpContext.Wrap(context);

        public HttpContext Create() => HttpContext.Wrap(new DefaultHttpContext());

        public HttpContext? TryWrap(IHttpContextAccessor accessor)
        {
            ArgumentNullException.ThrowIfNull(accessor);
            Microsoft.AspNetCore.Http.HttpContext? context = accessor.HttpContext;
            return context is null ? null : HttpContext.Wrap(context);
        }
    }

}

