using FluentValidation.Results;

namespace BookingApp.BusinessLayer.Base
{
    public class BaseResult<T>
    {
        public T? Data { get; set; }
        public bool IsSuccessfull => Errors == null || !Errors.Any();
        public bool IsFailure => !IsSuccessfull;
        public IEnumerable<object> Errors { get; set; }

        public static BaseResult<T> Success(T? Data)
        {
            return new BaseResult<T> { Data = Data };
        }

        public static BaseResult<T> Success()
        {
            return new BaseResult<T> { Errors = null };
        }

        public static BaseResult<T> Fail(string errorMessage)
        {
            return new BaseResult<T>
            {
                Errors = new[]
                {
                    new
                    {
                        ErrorMessage = errorMessage
                    }

                }
            };
        }

        public static BaseResult<T> Fail(List<ValidationFailure> failures)
        {
            return new BaseResult<T>
            {
                Errors = (from failure in failures
                          select new
                          {
                              PropertyName = failure.PropertyName,
                              ErrorMessage = failure.ErrorMessage
                          })

            };
        }
    }
}
