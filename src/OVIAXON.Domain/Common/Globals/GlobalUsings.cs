// ========== BASIC .NET ==========
// ========== FILE / MIME / MEDIA ==========

// ========== TESTING ==========
global using Castle.Core;
global using Castle.Core.Internal;
global using Castle.DynamicProxy.Generators.Emitters;
global using FakeItEasy;
global using FileSignatures.Formats;
global using Google.Api.Gax.Grpc;
global using Google;
global using Google.Api.Gax.ResourceNames;
global using Google.Apis.Auth;
global using Google.Apis.Auth.OAuth2;
global using Google.Apis.Services;
global using Google.Cloud.CertificateManager.V1;
global using Google.Cloud.Kms.V1;
global using Google.Cloud.SecretManager.V1;
global using Google.Protobuf.WellKnownTypes;
// ========== SECURITY / CRYPTO ==========

// ========== SERIALIZATION / JSON ==========
//global using Newtonsoft.Json;
//global using Newtonsoft.Json.Linq;
// ========== SERIALIZATION / JSON ==========

// ========== GEOSPATIAL ==========
global using Grpc.Core;
global using Konscious.Security.Cryptography;
// ========== GEOSPATIAL ==========

// ========== FILE / MIME / MEDIA ==========
global using MetadataExtractor;
global using MetadataExtractor.Formats.Photoshop;
global using Microsoft.AspNetCore.Authentication;
global using Microsoft.AspNetCore.Authentication.OAuth;
global using Microsoft.AspNetCore.Builder;
global using Microsoft.AspNetCore.Components.Web;
global using Microsoft.AspNetCore.DataProtection.KeyManagement;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Rendering;
// ========== CREDENTIALS / SECRET PROVIDERS ==========

// ========== DATABASE PROVIDERS ==========
global using Microsoft.Data.SqlClient;
global using Microsoft.Data.Sqlite;
global using Microsoft.Data.SqlTypes;
global using Microsoft.Extensions.Caching.Memory;
// ========== BASIC .NET ==========

// ========== CONFIGURATION / DI / ASP.NET ==========
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Logging.Abstractions;
global using Microsoft.Extensions.Options;
global using Microsoft.Identity.Client;
global using Microsoft.IO;
// ========== DATABASE TYPES / VENDOR TYPES ==========

// ========== SQL HELPERS ==========
global using Microsoft.SqlServer.Server;
global using Microsoft.SqlServer.Types;
global using MimeDetective.Diagnostics;
global using MimeDetective.Storage;
global using MySqlConnector;
global using Mysqlx.Crud;
global using MySqlX.XDevAPI;
global using MySqlX.XDevAPI.Common;
global using NetTopologySuite;
global using NetTopologySuite.Geometries;
global using NetTopologySuite.Noding;
global using Newtonsoft.Json.Linq;
global using Npgsql;
global using Npgsql.Internal;
global using Npgsql.Internal.Postgres;
global using Npgsql.PostgresTypes;
global using NpgsqlTypes;
global using Oracle.ManagedDataAccess.Client;
// ========== DATABASE PROVIDERS ==========

// ========== DATABASE TYPES / VENDOR TYPES ==========
global using Oracle.ManagedDataAccess.Types;
// ========== SQL HELPERS ==========

// ========== SECURITY / CRYPTO ==========
global using Org.BouncyCastle.Crypto;
global using Org.BouncyCastle.Ocsp;
global using Org.BouncyCastle.Security.Certificates;
global using Org.BouncyCastle.Tls;
global using Org.BouncyCastle.Utilities;
// ========== TESTING ==========

// ========== PROJECT NAMESPACES ==========
global using OVIAXON.Domain.Aggregates;
global using OVIAXON.Domain.Data.Options.Core;
global using OVIAXON.Domain.Data.Options.Diagnostics;
global using OVIAXON.Domain.Data.Options.MySql;
global using OVIAXON.Domain.Data.Options.Oracle;
global using OVIAXON.Domain.Data.Options.PostgreSql;
global using OVIAXON.Domain.Data.Options.Sqlite;
global using OVIAXON.Domain.Data.Options.SqlServer;
global using OVIAXON.Domain.Entities;
global using OVIAXON.Domain.Enums;
global using OVIAXON.Domain.Events;
global using OVIAXON.Domain.Exceptions;
global using OVIAXON.Domain.Extensions.SqlServerExtensions;
global using OVIAXON.Domain.Extensions.SqlServerExtensions.SqlServerDataReaderExtensions;
global using OVIAXON.Domain.ExternalDlls;
global using OVIAXON.Domain.Helpers.DatabaseConfiguration;
global using OVIAXON.Domain.Helpers.Helpers.Methods;
global using OVIAXON.Domain.Helpers.Secrets;
global using OVIAXON.Domain.Helpers.Secrets.DependencyInjection;
global using OVIAXON.Domain.Helpers.SecurityHelper;
global using OVIAXON.Domain.Helpers.SorterHelper;
global using OVIAXON.Domain.Interfaces;
global using OVIAXON.Domain.Interfaces.Entities;
global using OVIAXON.Domain.Secrets.Abstractions;
global using OVIAXON.Domain.Secrets.Credentials;
global using OVIAXON.Domain.Secrets.Credentials.Aws;
global using OVIAXON.Domain.Secrets.Credentials.Azure;
global using OVIAXON.Domain.Secrets.Credentials.Google;
global using OVIAXON.Domain.Secrets.Credentials.SecretReferenceResolver;
global using OVIAXON.Domain.Secrets.Options;
global using OVIAXON.Domain.Secrets.Options.Aws;
global using OVIAXON.Domain.Secrets.Options.Azure;
global using OVIAXON.Domain.Secrets.Options.Google;
global using OVIAXON.Domain.Secrets.Options.HashiCorpVault;
global using OVIAXON.Domain.Secrets.Options.Kubernetes;
global using OVIAXON.Domain.Secrets.Options.Public;
global using OVIAXON.Domain.Secrets.Providers.Aws.CertificatesManager;
global using OVIAXON.Domain.Secrets.Providers.Aws.KeysManager;
global using OVIAXON.Domain.Secrets.Providers.Aws.SecretsManager;
global using OVIAXON.Domain.Secrets.Providers.Azure.CertificateManager;
global using OVIAXON.Domain.Secrets.Providers.Azure.KeyManager;

global using OVIAXON.Domain.Secrets.Providers.Azure.SecretManager;
global using OVIAXON.Domain.Secrets.Providers.Caching;
global using OVIAXON.Domain.Secrets.Providers.Configuration;
global using OVIAXON.Domain.Secrets.Providers.Environment;
global using OVIAXON.Domain.Secrets.Providers.Fallback;
global using OVIAXON.Domain.Secrets.Providers.GoogleCloud.CertificatesManager;
global using OVIAXON.Domain.Secrets.Providers.GoogleCloud.KeysManager;
global using OVIAXON.Domain.Secrets.Providers.GoogleCloud.SecretsManager;
global using OVIAXON.Domain.Secrets.Providers.Null;
global using OVIAXON.Domain.Secrets.Providers.Retry;
global using OVIAXON.Domain.Services;
global using OVIAXON.Domain.Services.IdentityNormalizer;
global using OVIAXON.Domain.ValueObjects;
// ========== PROJECT NAMESPACES ==========
// Messi Dribbles attemps(success) : 35(24)
// ========== HELPERS PACKAGES ==========
global using PhoneNumbers;
// ========== CONFIGURATION / DI / ASP.NET ==========

// ========== CREDENTIALS / SECRET PROVIDERS ==========
global using Polly;
global using Polly.Retry;
global using Serilog.Configuration;
global using Serilog.Data;
global using SixLabors.ImageSharp;
global using System;
global using System.Net.Http;
global using System.Net.Http.Headers;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Buffers;
global using System.Collections;
global using System.Collections.Concurrent;
global using System.Collections.Generic;
global using System.Collections.ObjectModel;
global using System.Collections.Specialized;
global using System.ComponentModel;
global using System.ComponentModel.DataAnnotations;
global using System.Configuration;
global using System.Data;
global using System.Data.Common;
global using System.Data.SqlTypes;
global using System.Diagnostics;
global using System.Diagnostics.CodeAnalysis;
global using System.Diagnostics.Metrics;
global using System.Drawing;
global using System.Globalization;
global using System.Net;
global using System.Net.Http;
global using System.Net.NetworkInformation;
global using System.Numerics;
global using System.Reflection;
global using System.Runtime.CompilerServices;
global using System.Runtime.InteropServices;
global using System.Security;
global using System.Security.Cryptography;
global using System.Security.Cryptography.X509Certificates;
global using System.Text;
global using System.Text.Json;
global using System.Text.Json.Serialization;
global using System.Text.RegularExpressions;
global using System.Text.RegularExpressions;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Xml;
global using static Dapper.SqlMapper;
global using static Google.Api.Gax.Grpc.Gcp.AffinityConfig.Types;
//global using LibPostal;
// ========== HELPERS PACKAGES ========== 


// ========== COMMON ALIASES ==========
global using static Google.Rpc.Context.AttributeContext.Types;
global using static MimeDetective.Definitions.DefaultDefinitions.FileTypes;
global using static OVIAXON.Domain.ExternalDlls.LibPostalService;
global using static OVIAXON.Domain.Helpers.Helpers.Methods.FileStringHelpers;
global using static OVIAXON.Domain.Helpers.DatabaseHelpers;
global using static OVIAXON.Domain.Secrets.Options.Aws.AwsHelpers;
global using static OVIAXON.Domain.Secrets.Options.Azure.AzureHelpers;
global using static OVIAXON.Domain.Secrets.Options.Google.GoogleHelpers;
global using static OVIAXON.Domain.Services.EnterprisePhonenumberService;
global using DiagnosticsOptions = OVIAXON.Domain.Secrets.Options.Public.DiagnosticsOptions;
global using Environment = System.Environment;
global using NetworkOptions = OVIAXON.Domain.Secrets.Options.Public.NetworkOptions;
global using Point = NetTopologySuite.Geometries.Point;
global using RetryOptions = OVIAXON.Domain.Secrets.Options.Public.RetryOptions;
using Castle.Core.Configuration;
using Google.Api;
using Google.Protobuf;
using OVIAXON.Domain.Extensions.DbExtensions.DbParameterExtensions;
using Serilog.Sinks.Http.Private;
using System.Runtime.ConstrainedExecution;
using static Grpc.Core.Metadata;