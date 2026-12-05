using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Security.Password
{

    internal sealed class Argon2_Phc_Tester
    {


        public async Task<bool> Use()
        {

            Argon2PasswordHasherOptions options = new();

            Argon2PasswordHasher hasher = new(
                options,
                new PepperProvider());

            // ============================================
            string storedHash = await hasher.HashAsync(
                "Correct Horse Battery Staple");

            // ============================================

            bool isValid = await hasher.VerifyAsync(
                "Correct Horse Battery Staple",
                storedHash);
            return true;


            if (!isValid)
            {
                return false;
            }

            if (await hasher.NeedsRehashAsync(user.PasswordHash))
            {
                string upgradedHash = await hasher.HashAsync(
                    submittedPassword);

                await userRepository.UpdatePasswordHashAsync(
                    user.Id,
                    upgradedHash);
            }

            return true;

        }

    }


    internal class PepperProvider : IArgon2PepperProvider
    {
        public ValueTask<Argon2PepperKey> GetCurrentKeyAsync(CancellationToken cancellationToken)
        {
            return ValueTask.FromResult(new Argon2PepperKey(
                new byte[1234],
                new byte[234567]));
        }


        public ValueTask<byte[]?> GetSecretCopyAsync(
            ReadOnlyMemory<byte> keyId,
            CancellationToken cancellationToken)
        {

            return ValueTask.FromResult<byte[]?>(new byte[1234]);

        }

        public PepperProvider()
        {

        }

    }

}
