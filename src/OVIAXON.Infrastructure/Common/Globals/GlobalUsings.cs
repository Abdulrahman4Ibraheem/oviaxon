// ========== BASIC .NET ==========
global using System.Buffers.Binary;
global using System.Collections.Immutable;
global using System.Collections.Frozen;
global using System.Text.Json.Nodes;
global using System.Net.Sockets;
global using System.Runtime.Versioning;
global using System.Runtime.ExceptionServices;

global using Microsoft.Extensions.DependencyInjection.Extensions;
global using Microsoft.Extensions.Diagnostics.HealthChecks;
global using Microsoft.Extensions.Caching.Memory;
global using Microsoft.Win32.SafeHandles;


global using Addressing.Net;
global using Addressing.Net.Abstractions;
global using Addressing.Net.Runtime.Remote;
global using Amazon;
global using Amazon.SecretsManager;
global using Amazon.SecretsManager.Model;
global using Amazon.CertificateManager;
global using Amazon.CertificateManager.Model;
global using Amazon.KeyManagementService;
global using Amazon.KeyManagementService.Model;
global using Amazon.Runtime;
global using Amazon.Runtime.CredentialManagement;
global using Amazon.Runtime.Credentials;
global using Amazon.S3;
global using Amazon.S3.Model;
global using Amazon.SecurityToken;
global using Amazon.SecurityToken.Model;
global using Azure;
global using Azure.Core;
global using Azure.Identity;
global using Azure.Security.KeyVault.Certificates;
global using Azure.Security.KeyVault.Keys;
global using Azure.Security.KeyVault.Secrets;

global using Google.Protobuf.Collections;
// ========== FILE / MIME / MEDIA ==========

// ========== Domain ==========

global using OVIAXON.Domain.Entities;
global using OVIAXON.Domain.Services.Network;



global using OVIAXON.Infrastructure.Common.Constants;
global using OVIAXON.Infrastructure.Common.Helpers;

// ========== CLOUD PROVIDERS ==========
global using OVIAXON.Infrastructure.Configurations.Options.Cloud;
global using OVIAXON.Infrastructure.Configurations.Options.Cloud.GoogleOptions;
global using OVIAXON.Infrastructure.Configurations.Options.Cloud.AmazonOptions;
global using OVIAXON.Infrastructure.Configurations.Options.Cloud.AzureOptions;

// ========== DATABASE PROVIDERS ==========
global using OVIAXON.Infrastructure.Configurations.Options;
global using OVIAXON.Infrastructure.Configurations.Options.Database;
global using OVIAXON.Infrastructure.Configurations.Options.Database.MySqlOptions;
global using OVIAXON.Infrastructure.Configurations.Options.Database.OracleOptions;
global using OVIAXON.Infrastructure.Configurations.Options.Database.PostgreSqlOptions;
global using OVIAXON.Infrastructure.Configurations.Options.Database.SqliteOptions;
global using OVIAXON.Infrastructure.Configurations.Options.Database.SqlServerOptions;

global using OVIAXON.Infrastructure.Cloud;
global using OVIAXON.Infrastructure.Cloud.Amazon;
global using OVIAXON.Infrastructure.Cloud.Google;
global using OVIAXON.Infrastructure.Cloud.Azure;

global using OVIAXON.Infrastructure.Persistence;
global using OVIAXON.Infrastructure.Persistence.Abstractions;
global using OVIAXON.Infrastructure.Persistence.ADO;
global using OVIAXON.Infrastructure.Persistence.EntityFramework;

global using OVIAXON.Infrastructure.Security;
global using OVIAXON.Infrastructure.Security.Secrets;
global using OVIAXON.Infrastructure.Services.Identity;
global using OVIAXON.Infrastructure.Services.Security.Certificates;
global using OVIAXON.Infrastructure.Services.Security.Certificates.Abstractions;
global using OVIAXON.Infrastructure.Services.Network;
global using OVIAXON.Infrastructure.ValueObjects.Networking;


global using Polly.Timeout;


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
global using Google.LongRunning;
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
global using Microsoft.Extensions.Configuration;
// ========== CREDENTIALS / SECRET PROVIDERS ==========

// ========== DATABASE PROVIDERS ==========
global using Microsoft.Data.SqlClient;
global using Microsoft.Data.Sqlite;
global using Microsoft.Data.SqlTypes;
global using Microsoft.Extensions.Caching.Memory;
// ========== BASIC .NET ==========

// ========== CONFIGURATION / DI / ASP.NET ==========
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
global using OVIAXON.Domain.Enums;
global using OVIAXON.Domain.Events;
global using OVIAXON.Domain.Exceptions;
global using OVIAXON.Domain.Extensions.SqlServerExtensions;
global using OVIAXON.Domain.Extensions.SqlServerExtensions.SqlServerDataReaderExtensions;
global using OVIAXON.Domain.Helpers.DatabaseConfiguration;
global using OVIAXON.Domain.Helpers.Helpers.Methods;
global using OVIAXON.Domain.Helpers.Secrets;
global using OVIAXON.Domain.Helpers.Secrets.DependencyInjection;
global using OVIAXON.Domain.Helpers.SecurityHelper;
global using OVIAXON.Domain.Helpers.SorterHelper;
global using OVIAXON.Domain.Interfaces;
global using OVIAXON.Domain.Interfaces.Entities;
global using OVIAXON.Domain.Secrets.Options;
global using OVIAXON.Domain.Secrets.Options.HashiCorpVault;
global using OVIAXON.Domain.Secrets.Options.Kubernetes;

global using OVIAXON.Domain.Secrets.Providers.Azure.SecretManager;
global using OVIAXON.Domain.Secrets.Providers.Caching;
global using OVIAXON.Domain.Secrets.Providers.Configuration;
global using OVIAXON.Domain.Secrets.Providers.Environment;
global using OVIAXON.Domain.Secrets.Providers.Fallback;
global using OVIAXON.Domain.Secrets.Providers.GoogleCloud.CertificatesManager;
global using OVIAXON.Domain.Secrets.Providers.GoogleCloud.KeysManager;
global using OVIAXON.Domain.Secrets.Providers.Null;
global using OVIAXON.Domain.Secrets.Providers.Retry;
global using OVIAXON.Domain.Services;
global using OVIAXON.Domain.ValueObjects;
// ========== PROJECT NAMESPACES ==========
// Messi Dribbles attemps(success) : 35(24)
// ========== HELPERS PACKAGES ==========
global using PhoneNumbers;
// ========== CONFIGURATION / DI / ASP.NET ==========

// ========== CREDENTIALS / SECRET PROVIDERS ==========
global using Polly;
global using Polly.Retry;
//global using Serilog.Configuration;
//global using Serilog.Data;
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
global using System.Xml;

// ============ Clouds ==========
global using Email = global::OVIAXON.Domain.Entities.Email;

// ============ Clouds ==========

global using Google_Api_Gax_Expiration = global::Google.Api.Gax.Expiration;
global using Google_Cloud_SecretManager_V1_CreateSecretRequest = global::Google.Cloud.SecretManager.V1.CreateSecretRequest;
global using Google_Cloud_SecretManager_V1_DeleteSecretRequest = global::Google.Cloud.SecretManager.V1.DeleteSecretRequest;
global using Google_Cloud_SecretManager_V1_UpdateSecretRequest = global::Google.Cloud.SecretManager.V1.UpdateSecretRequest;
global using Google_Cloud_SecretManager_V1_ListSecretsRequest = global::Google.Cloud.SecretManager.V1.ListSecretsRequest;

global using AmazonCloud_CreateSecretRequest = global::Amazon.SecretsManager.Model.CreateSecretRequest;
global using AmazonCloud_SecretManager_ResourceNotFoundException = global::Amazon.SecretsManager.Model.ResourceNotFoundException;
global using AmazonCloud_CertificateManager_ResourceNotFoundException = global::Amazon.CertificateManager.Model.ResourceNotFoundException;
global using AmazonCloud_KeyManagementService_NotFoundException = global::Amazon.KeyManagementService.Model.NotFoundException;

// ============ Microsoft ==========
global using Microsoft_Extensions_Diagnostic_HealthChecks_HealthCheckResult = Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult;
global using Microsoft_Extensions_Diagnostic_HealthChecks_HealthCheckContext = Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckContext;
global using static Google.Api.Gax.Grpc.Gcp.AffinityConfig.Types;
//global using LibPostal;
// ========== HELPERS PACKAGES ========== 


// ========== COMMON ALIASES ==========
global using static Google.Rpc.Context.AttributeContext.Types;
global using static MimeDetective.Definitions.DefaultDefinitions.FileTypes;
global using OVIAXON.Infrastructure.Services;
global using OVIAXON.Infrastructure.Services.ExternalDll;
global using OVIAXON.Infrastructure.Services.ExternalDll.AddressServices;
global using static OVIAXON.Domain.Helpers.Helpers.Methods.FileStringHelpers;
global using static OVIAXON.Domain.Helpers.DatabaseHelpers;
global using static OVIAXON.Domain.Services.EnterprisePhonenumberService;
global using DiagnosticsOptions = OVIAXON.Infrastructure.Configurations.Options.Cloud;
global using Environment = System.Environment;
global using NetworkOptions = OVIAXON.Infrastructure.Configurations.Options.Cloud;
global using Point = NetTopologySuite.Geometries.Point;
global using RetryOptions = OVIAXON.Infrastructure.Configurations.Options.Cloud;
global using Castle.Core.Configuration;
global using Google.Api;
global using Google.Protobuf;
global using OVIAXON.Domain.Extensions.DbExtensions.DbParameterExtensions;
global using Serilog.Sinks.Http.Private;
global using System.Runtime.ConstrainedExecution;
global using static Grpc.Core.Metadata;




