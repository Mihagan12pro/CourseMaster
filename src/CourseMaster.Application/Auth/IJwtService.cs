using CourseMaster.Application.Auth.Contracts;

namespace CourseMaster.Application.Auth
{
    public interface IJwtService
    {
        /// <summary>
        /// Creates jwt with symmetric digital signature
        /// </summary>
        /// <param name="createTokenDto"></param>
        /// <returns></returns>
        string CreateJwtSymmetric(CreateSymmetricTokenDto createTokenDto);
    }
}
