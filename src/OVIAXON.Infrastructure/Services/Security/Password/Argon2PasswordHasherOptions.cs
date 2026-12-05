using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    public sealed record Argon2PasswordHasherOptions
    {
        public int MemoryCostKiB { get; init; } = 65_536;

        public int TimeCost { get; init; } = 3;

        public int Lanes { get; init; } = 4;

        public int Threads { get; init; } = 1;

        public int HashLengthBytes { get; init; } = 32;

        public int MaximumVerifyMemoryKiB { get; init; } = 262_144;

        public int MaximumVerifyTimeCost { get; init; } = 10;

        public int MaximumVerifyLanes { get; init; } = 8;

        public int MaximumPasswordUtf8Bytes { get; init; } = 4096;

        public int MaximumConcurrentOperations { get; init; } = 2;

        public int QueueTimeoutMilliseconds { get; init; } = 2000;

        internal void Validate()
        {
            if (Lanes is < 1 or > 255)
            {
                throw new ArgumentOutOfRangeException(nameof(Lanes));
            }

            if (Threads < 1 || Threads > Lanes)
            {
                throw new ArgumentOutOfRangeException(nameof(Threads));
            }

            if (MemoryCostKiB < 8 * Lanes)
            {
                throw new ArgumentOutOfRangeException(nameof(MemoryCostKiB));
            }

            if (TimeCost < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(TimeCost));
            }

            if (HashLengthBytes is < 12 or > 64)
            {
                throw new ArgumentOutOfRangeException(nameof(HashLengthBytes));
            }

            if (MaximumVerifyMemoryKiB < MemoryCostKiB)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaximumVerifyMemoryKiB));
            }

            if (MaximumVerifyTimeCost < TimeCost)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaximumVerifyTimeCost));
            }

            if (MaximumVerifyLanes < Lanes
                || MaximumVerifyLanes > 255)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaximumVerifyLanes));
            }

            if (MaximumPasswordUtf8Bytes < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaximumPasswordUtf8Bytes));
            }

            if (MaximumConcurrentOperations < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(MaximumConcurrentOperations));
            }

            if (QueueTimeoutMilliseconds < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(QueueTimeoutMilliseconds));
            }
        }
    }

}
