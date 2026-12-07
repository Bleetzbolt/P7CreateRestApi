using P7CreateRestApi.Domain;
using P7CreateRestApi.Enums;

namespace P7CreateRestApi.Structure
{
    public struct St_DTOResult<T>
    {
        public T? DTO  { get; set; }

        public UpdateResult UpdateResult{ get; set; }
    }
}
