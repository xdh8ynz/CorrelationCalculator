using Core.Data;
using System.Collections.Generic;
using System.Text;

namespace Core.Tools
{
    public static class CorrelationReportBuilder
    {
        public static string buildCorrelationResultReport(List<CorrelationResult> correlationResults)
        {
            StringBuilder stringBuilder = new StringBuilder();

            for (int i=0; i<correlationResults.Count; ++i)
            {
                stringBuilder.AppendLine(correlationResults[i].ToString());
                stringBuilder.AppendLine();
            }

            return stringBuilder.ToString();
        }

        public static string buildErrorReport(string message)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("=========Ошибка=========");
            stringBuilder.AppendLine(message);
            return stringBuilder.ToString();
        }
    }
}
