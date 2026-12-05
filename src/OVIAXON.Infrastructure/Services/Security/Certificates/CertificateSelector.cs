
namespace OVIAXON.Infrastructure.Services.Security.Certificates
{

    public enum CertificateSelectionMode
    {
        Strict,
        BestMatch
    }

    public enum CertificateSelectionStatus
    {
        Success,
        NotFound,
        Ambiguous
    }

    /// <summary>
    /// One official .NET Find() operation.
    /// </summary>
    public sealed record CertificateFindCriterion
    {
        public required X509FindType FindType { get; init; }
        public required object FindValue { get; init; }
        /// <summary>
        /// Passed directly to X509Certificate2Collection.Find().
        /// </summary>
        public bool ValidOnly { get; init; } = true;
    }

    /// <summary>
    /// A custom condition for something not directly represented by X509FindType.
    /// </summary>
    public sealed record CertificatePredicate
    {
        public required string Name { get; init; }
        public required Func<X509Certificate2, bool> Match { get; init; }
    }

    /// <summary>
    /// Optional preference used only by BestMatch.
    /// It does not reject a certificate; it only increases its score.
    /// </summary>
    public sealed record CertificatePreference
    {
        public required string Name { get; init; }

        public required int Score { get; init; }

        public required Func<X509Certificate2, bool> Match { get; init; }
    }

    /// <summary>
    /// Modern .NET thumbprint search.
    /// This exists separately because Find(X509FindType.FindByThumbprint, ...)
    /// historically searched SHA-1; FindByThumbprint() supports arbitrary
    /// supported hash algorithms in .NET 10.
    /// </summary>
    public sealed record CertificateThumbprintSearch
    {
        public required HashAlgorithmName Algorithm { get; init; }

        public required string ThumbprintHex { get; init; }
    }

    public sealed record CertificateSelectionOptions
    {
        public CertificateSelectionMode Mode { get; init; }
            = CertificateSelectionMode.Strict;

        /// <summary>
        /// Official X509Certificate2Collection.Find() operations.
        /// Applied in order.
        /// </summary>
        public IReadOnlyList<CertificateFindCriterion> Find { get; init; }
            = Array.Empty<CertificateFindCriterion>();

        /// <summary>
        /// .NET 10 native FindByThumbprint search.
        /// Applied before the normal Find() pipeline.
        /// </summary>
        public IReadOnlyList<CertificateThumbprintSearch> Thumbprints { get; init; }
            = Array.Empty<CertificateThumbprintSearch>();

        /// <summary>
        /// Additional application-specific hard filters.
        /// </summary>
        public IReadOnlyList<CertificatePredicate> RequiredPredicates { get; init; }
            = Array.Empty<CertificatePredicate>();

        /// <summary>
        /// Preferences used only by BestMatch.
        /// </summary>
        public IReadOnlyList<CertificatePreference> Preferences { get; init; }
            = Array.Empty<CertificatePreference>();
    }

    public sealed record CertificateSelectionCandidate
    {
        public required X509Certificate2 Certificate { get; init; }

        public int Score { get; init; }

        public IReadOnlyList<string> MatchedPreferences { get; init; }
            = Array.Empty<string>();
    }

    public sealed record CertificateSelectionResult
    {
        public required CertificateSelectionStatus Status { get; init; }

        public X509Certificate2? Certificate { get; init; }

        public IReadOnlyList<X509Certificate2> Candidates { get; init; }
            = Array.Empty<X509Certificate2>();

        public IReadOnlyList<CertificateSelectionCandidate> RankedCandidates { get; init; }
            = Array.Empty<CertificateSelectionCandidate>();

        public string? Message { get; init; }

        public static CertificateSelectionResult Success(
            X509Certificate2 certificate,
            IReadOnlyList<X509Certificate2> candidates,
            IReadOnlyList<CertificateSelectionCandidate> rankedCandidates)
            => new()
            {
                Status = CertificateSelectionStatus.Success,
                Certificate = certificate,
                Candidates = candidates,
                RankedCandidates = rankedCandidates
            };

        public static CertificateSelectionResult NotFound(
            string message)
            => new()
            {
                Status = CertificateSelectionStatus.NotFound,
                Message = message
            };

        public static CertificateSelectionResult Ambiguous(
            IReadOnlyList<X509Certificate2> candidates,
            IReadOnlyList<CertificateSelectionCandidate> rankedCandidates,
            string message)
            => new()
            {
                Status = CertificateSelectionStatus.Ambiguous,
                Candidates = candidates,
                RankedCandidates = rankedCandidates,
                Message = message
            };
    }

    public sealed class X509CertificateSelector
    {
        public CertificateSelectionResult Select(
            X509Certificate2Collection certificates,
            CertificateSelectionOptions options)
        {
            ArgumentNullException.ThrowIfNull(certificates);
            ArgumentNullException.ThrowIfNull(options);

            if (certificates.Count == 0)
            {
                return CertificateSelectionResult.NotFound(
                    "The certificate collection is empty.");
            }

            X509Certificate2Collection candidates = certificates;

            // ================================================================
            // 1. Native .NET 10 thumbprint search
            // ================================================================

            foreach (var thumbprint in options.Thumbprints)
            {
                candidates = FindByThumbprint(
                    candidates,
                    thumbprint);
            }

            // ================================================================
            // 2. Native X509Certificate2Collection.Find()
            // ================================================================

            foreach (var criterion in options.Find)
            {
                candidates = candidates.Find(
                    criterion.FindType,
                    criterion.FindValue,
                    criterion.ValidOnly);
            }

            // ================================================================
            // 3. Application-specific predicates
            // ================================================================

            foreach (var predicate in options.RequiredPredicates)
            {
                candidates = Filter(
                    candidates,
                    predicate.Match);
            }

            if (candidates.Count == 0)
            {
                return CertificateSelectionResult.NotFound(
                    "No certificate satisfies all required selection criteria.");
            }

            // ================================================================
            // 4. Strict mode
            // ================================================================

            if (options.Mode == CertificateSelectionMode.Strict)
            {
                if (candidates.Count > 1)
                {
                    return CertificateSelectionResult.Ambiguous(
                        ToArray(candidates),
                        BuildRankings(candidates, options.Preferences),
                        "Multiple certificates satisfy the required criteria.");
                }

                return CertificateSelectionResult.Success(
                    candidates[0],
                    ToArray(candidates),
                    BuildRankings(candidates, options.Preferences));
            }

            // ================================================================
            // 5. BestMatch mode
            // ================================================================

            var ranked = BuildRankings(
                candidates,
                options.Preferences);

            var highestScore = ranked.Max(x => x.Score);

            var best = ranked
                .Where(x => x.Score == highestScore)
                .ToArray();

            // Never silently choose between equal top candidates.
            if (best.Length > 1)
            {
                return CertificateSelectionResult.Ambiguous(
                    best.Select(x => x.Certificate).ToArray(),
                    ranked,
                    "Multiple certificates have the same highest match score.");
            }

            return CertificateSelectionResult.Success(
                best[0].Certificate,
                ToArray(candidates),
                ranked);
        }

        private static X509Certificate2Collection FindByThumbprint(
            X509Certificate2Collection source,
            CertificateThumbprintSearch criterion)
        {
            return source.FindByThumbprint(
                criterion.Algorithm,
                criterion.ThumbprintHex);
        }

        private static X509Certificate2Collection Filter(
            X509Certificate2Collection source,
            Func<X509Certificate2, bool> predicate)
        {
            var result = new X509Certificate2Collection();

            foreach (var certificate in source)
            {
                if (predicate(certificate))
                {
                    result.Add(certificate);
                }
            }

            return result;
        }

        private static IReadOnlyList<CertificateSelectionCandidate>
            BuildRankings(
                X509Certificate2Collection certificates,
                IReadOnlyList<CertificatePreference> preferences)
        {
            var result = new List<CertificateSelectionCandidate>(
                certificates.Count);

            foreach (var certificate in certificates)
            {
                var score = 0;
                var matched = new List<string>();

                foreach (var preference in preferences)
                {
                    if (!preference.Match(certificate))
                    {
                        continue;
                    }

                    checked
                    {
                        score += preference.Score;
                    }

                    matched.Add(preference.Name);
                }

                result.Add(
                    new CertificateSelectionCandidate
                    {
                        Certificate = certificate,
                        Score = score,
                        MatchedPreferences = matched
                    });
            }

            return new ReadOnlyCollection<CertificateSelectionCandidate>(
                result
                    .OrderByDescending(x => x.Score)
                    .ThenByDescending(x => x.Certificate.NotAfter)
                    .ToList());
        }

        private static X509Certificate2[] ToArray(
            X509Certificate2Collection collection)
        {
            var result = new X509Certificate2[collection.Count];

            collection.CopyTo(result, 0);

            return result;
        }
    
    }


    public static class X509CertificatePredicates
    {
        public static CertificatePredicate HasPrivateKey(
            bool required = true)
        {
            return new CertificatePredicate
            {
                Name = $"HasPrivateKey={required}",
                Match = c => c.HasPrivateKey == required
            };
        }

        public static CertificatePredicate PrivateKeyAccessible()
        {
            return new CertificatePredicate
            {
                Name = "PrivateKeyAccessible",
                Match = HasAccessiblePrivateKey
            };
        }

        private static bool HasAccessiblePrivateKey(
            X509Certificate2 certificate)
        {
            if (!certificate.HasPrivateKey)
                return false;

            try
            {
                using RSA? rsa = certificate.GetRSAPrivateKey();
                if (rsa is not null)
                    return true;
            }
            catch (CryptographicException)
            {
                // Continue.
            }

            try
            {
                using ECDsa? ecdsa = certificate.GetECDsaPrivateKey();
                if (ecdsa is not null)
                    return true;
            }
            catch (CryptographicException)
            {
                // Continue.
            }

            try
            {
                using DSA? dsa = certificate.GetDSAPrivateKey();
                return dsa is not null;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }


        public static CertificatePredicate DnsName(
            string dnsName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dnsName);

            return new CertificatePredicate
            {
                Name = $"SAN DNS={dnsName}",
                Match = c =>
                    c.Extensions
                        .OfType<X509SubjectAlternativeNameExtension>()
                        .SelectMany(x => x.EnumerateDnsNames())
                        .Any(x =>
                            string.Equals(
                                x,
                                dnsName,
                                StringComparison.OrdinalIgnoreCase))
            };
        }

        public static CertificatePredicate IpAddress(
            IPAddress address)
        {
            ArgumentNullException.ThrowIfNull(address);

            return new CertificatePredicate
            {
                Name = $"SAN IP={address}",
                Match = c =>
                    c.Extensions
                        .OfType<X509SubjectAlternativeNameExtension>()
                        .SelectMany(x => x.EnumerateIPAddresses())
                        .Any(x => x.Equals(address))
            };

        }

        public static CertificatePredicate PublicKeyAlgorithm(
        string oid)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(oid);

            return new CertificatePredicate
            {
                Name = $"PublicKeyAlgorithm={oid}",
                Match = c =>
                    string.Equals(
                        c.PublicKey.Oid?.Value,
                        oid,
                        StringComparison.Ordinal)
            };
        }

        public static CertificatePredicate MinimumKeySize(
            int bits)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bits);

            return new CertificatePredicate
            {
                Name = $"MinimumKeySize={bits}",
                Match = c =>
                {
                    try
                    {
                        using RSA? rsa = c.GetRSAPublicKey();

                        if (rsa is not null)
                            return rsa.KeySize >= bits;

                        using ECDsa? ecdsa = c.GetECDsaPublicKey();

                        if (ecdsa is not null)
                            return ecdsa.KeySize >= bits;

                        using DSA? dsa = c.GetDSAPublicKey();

                        return dsa?.KeySize >= bits;
                    }
                    catch (CryptographicException)
                    {
                        return false;
                    }

                }

            };

        }


    }

    public class Use
    {
        public void HowToUse()
        {
            byte[] pfxBytes = new byte[16];
            string? password = null;
            X509Certificate2Collection certificates = X509CertificateLoader.
                LoadPkcs12Collection(pfxBytes, password);

            var options = new CertificateSelectionOptions
            {
                Mode = CertificateSelectionMode.Strict,
                Find =
                [
                    new CertificateFindCriterion
                    {
                        FindType = X509FindType.FindByApplicationPolicy,
                        FindValue = "1.3.6.1.5.5.7.3.2",
                        ValidOnly = true
                    }
                ],
                RequiredPredicates =
                [
                    X509CertificatePredicates.HasPrivateKey(),
                    X509CertificatePredicates.PrivateKeyAccessible(),
                    X509CertificatePredicates.DnsName("api.example.com")
                ]
            };

            var selector = new X509CertificateSelector();

            var result = selector.Select(
                certificates,
                options);

            if (result.Status == CertificateSelectionStatus.NotFound)
            {
                throw new InvalidOperationException(result.Message);
            }

            if (result.Status == CertificateSelectionStatus.Ambiguous)
            {
                throw new InvalidOperationException(result.Message);
            }

            X509Certificate2 certificate = result.Certificate!;


            var expectedSha256Thumbprint = certificate.Thumbprint;

            var options1 = new CertificateSelectionOptions
            {
                Mode = CertificateSelectionMode.Strict,

                Thumbprints =
                [
                    new CertificateThumbprintSearch
                    {
                        Algorithm = HashAlgorithmName.SHA256,
                        ThumbprintHex = expectedSha256Thumbprint
                    }
                ],
                RequiredPredicates =
                [
                    X509CertificatePredicates.HasPrivateKey(),
                    X509CertificatePredicates.PrivateKeyAccessible()
                ]
            };

            var options2 = new CertificateSelectionOptions
            {
                Mode = CertificateSelectionMode.BestMatch,
                Find =
                [
                    new CertificateFindCriterion
                    {
                        FindType = X509FindType.FindByApplicationPolicy,
                        FindValue = "1.3.6.1.5.5.7.3.2"
                    }
                    ],
                RequiredPredicates =
                [
                    X509CertificatePredicates.HasPrivateKey(),
                    X509CertificatePredicates.PrivateKeyAccessible()
                ],
                Preferences =
                [
                    new CertificatePreference
                    {
                        Name = "Preferred issuer",
                        Score = 100,
                        Match = c =>
                        c.Issuer.Contains(
                        "MyEnterpriseCA",
                        StringComparison.OrdinalIgnoreCase)
                    },
                    new CertificatePreference
                    {
                        Name = "RSA 4096",
                        Score = 50,
                        Match = c =>
                        {
                            using RSA? rsa = c.GetRSAPublicKey();

                            return rsa?.KeySize >= 4096;
                        }
                    },
                    new CertificatePreference
                    {
                        Name = "Long remaining lifetime",
                        Score = 20,
                        Match = c =>
                            c.NotAfter - DateTime.Now >
                            TimeSpan.FromDays(90)
                    }
                ]
            };

        }
    
    }

}
