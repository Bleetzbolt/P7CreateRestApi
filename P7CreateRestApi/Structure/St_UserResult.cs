using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;

namespace P7CreateRestApi.Structure
{
    public struct St_UserResult
    {
        public UserGetDTO? User  { get; set; }

        public UpdateResult UpdateResult{ get; set; }
    }
}
