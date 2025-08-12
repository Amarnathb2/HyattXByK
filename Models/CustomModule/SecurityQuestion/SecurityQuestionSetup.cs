using CMS.DataEngine;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hyatt.Models
{
    public class SecurityQuestionSetup : IConfigureOptions<SecurityQuestionViewModel>, ISecurityQuestionServices
    {
        private readonly IInfoProvider<SecurityQuestionsAnswersInfo> securityQuestionsInfoProvider;

        public SecurityQuestionSetup(IInfoProvider<SecurityQuestionsAnswersInfo> securityQuestionsInfoProvider)
        {
            this.securityQuestionsInfoProvider = securityQuestionsInfoProvider;
        }

        public void Configure(SecurityQuestionViewModel options)
        {
            options.SecurityQuestions = GetAllSecurityQuestions();
        }

        public List<SecurityQuestionItem> GetAllSecurityQuestions()
        {
            var allQuestions = securityQuestionsInfoProvider
                .Get()
                .GetEnumerableTypedResult();

            return allQuestions.Select(c => new SecurityQuestionItem
            {
                SecurityQuestion = c.SecurityQuestion,
            }).ToList();
        }

        public async Task<List<SecurityQuestionItem>> GetAllSecurityQuestionsAsync()
        {
            return await Task.Run(() => GetAllSecurityQuestions());
        }

    }
}
