using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Services.Identity
{
    public class EmailCollection
    {
        private List<Email> _emails;
        private Dictionary<Email, int> _emailsDictionary = new Dictionary<Email, int>();
        private Email? _currentPrimary = null;

        public EmailCollection(List<Email> emails, DateTime updateTime)
        {
            _emails = emails;
            AddEmailsAndSetPrimaries(emails, updateTime);
        }



        public bool HasPrimary => _currentPrimary != null;
        public Email? PrimaryEmail => _currentPrimary;

        // ========== إضافة مجموعة كاملة مع ضبط برايمري واحد ==========
        public void AddEmailsAndSetPrimaries(List<Email> emails, DateTime updateTime)
        {
            //ValidateUtcNow(updateTime);

            if (emails is null)
                return;

            for (int i = 0; i < emails.Count; i++)
            {
                if (!_emailsDictionary.ContainsKey(emails[i]))
                    _emailsDictionary[emails[i]] = i;
            }

            if (_emailsDictionary.Count == 0)
                return;


            List<Email> primaryEmails = new();

            for (int i = 0; i < emails.Count; i++)
            {
                if (_emailsDictionary.ContainsKey(emails[i]) && emails[i].IsPrimary_())
                    primaryEmails.Add(emails[i]);
            }

            if (primaryEmails.Count == 0)
            {

                Email? lastEmail = _emailsDictionary.Keys.FirstOrDefault();

                if (lastEmail != null)
                {
                    if (!lastEmail.IsPrimary_())
                        lastEmail.Prime(updateTime);

                    _currentPrimary = lastEmail;
                }
            }
            else if (primaryEmails.Count > 1)
            {

                for (int i = 1; i < primaryEmails.Count; i++)
                {
                    if (primaryEmails[i].IsPrimary_())
                        primaryEmails[i].Unprime(updateTime);
                }

                _currentPrimary = primaryEmails[0];
            }
            else
            {
                _currentPrimary = primaryEmails[0];
            }
        }


        // الخيار 1: رفض الإضافة إذا كان الإيميل الجديد برايمري ويوجد برايمري مسبقاً
        public bool TryAddRejectIfPrimaryExists(Email email)
        {
            if (_emailsDictionary.ContainsKey(email)) return false; // موجود مسبقاً

            if (email.IsPrimary_() && _currentPrimary != null)
                return false; // ممنوع إضافة برايمري ثانٍ

            _emailsDictionary[email] = 0;
            if (email.IsPrimary_())
                _currentPrimary = email;
            return true;
        }

        // الخيار 2: إضافة الإيميل الجديد مع جعله هو البرايمري، وإلغاء البرايمرية من القديم
        public bool TryAddAndReplacePrimary(Email email, DateTime updateTime)
        {
            //ValidateUtcNow(updateTime);

            if (email is null)
                throw new ArgumentNullException("\"email\" cannot be null");

            if (_emailsDictionary.ContainsKey(email))
                return false;


            if (!email.IsPrimary_())
            {
                _emailsDictionary[email] = 0;
                return true;
            }


            if (_currentPrimary != null)
                _currentPrimary.Unprime((updateTime));

            _emailsDictionary[email] = 0;
            _currentPrimary = email;
            return true;
        }

        // البحث السريع (O(1))
        public bool Contains(Email email) => _emailsDictionary.ContainsKey(email);


        public bool TryGetIndex(Email email, out int index)
        {
            return _emailsDictionary.TryGetValue(email, out index);
        }


        public IEnumerable<Email> GetAllEmails() => _emailsDictionary.Keys;

        // عدد العناصر
        public int Count => _emailsDictionary.Count;

    }

}
