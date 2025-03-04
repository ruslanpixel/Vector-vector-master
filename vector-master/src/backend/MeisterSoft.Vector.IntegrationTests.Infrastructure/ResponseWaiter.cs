using MeisterSoft.Common.IntegrationTests;
using Serilog;
using System;
using System.Threading.Tasks;

namespace MeisterSoft.Vector.IntegrationTests.Infrastructure
{
    public static class ResponseWaiter
    {
        public static async Task<TResponse> GetWaitRespose<TResponse>(
            Func<Task<TResponse>> action,
            Func<TResponse, bool> continuationCondition,
            bool withThrownException = true) where TResponse : Response
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            if (continuationCondition == null)
                throw new ArgumentNullException(nameof(continuationCondition));

            const int attempts = 30;
            const int delayInMilliseconds = 100;

            int attemptsCount = 0;
            TResponse response;
            do
            {
                await Task.Delay(TimeSpan.FromMilliseconds(delayInMilliseconds));
                response = await action.Invoke();

                if (attemptsCount == attempts) //todo: подумать проверять до или после
                {
                    if (withThrownException)
                        throw new Exception($"Number of attempts exceeded the maximum allowed ({attempts})");

                    break;
                }

                attemptsCount++;

            } while (continuationCondition.Invoke(response));

            //todo: выводить
            Log.Information($"The number of attempts to get is {attemptsCount}");

            return response;
        }
    }
}
