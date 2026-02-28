using AutoMapper;
using WepApi.Dtos.Categories;
using WepApi.Dtos.Products;
using WepApi.Model;

namespace WepApi.Helpers
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryUpdateDto, Category>();

            CreateMap<ProductCreateDto,Product>();
            CreateMap<Product, ProductDto>()
                .ForMember(dest=>dest.Category,opt=>opt.MapFrom(src=>src.Category.Name));
            CreateMap<ProductUpdateDto, Product>()
               .ForAllMembers(opt =>
               opt.Condition((src, dest, srcMember) => srcMember != null));

        }
    }

}
