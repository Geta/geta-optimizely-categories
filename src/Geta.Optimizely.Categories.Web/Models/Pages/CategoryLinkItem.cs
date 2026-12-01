using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Core;
using EPiServer.DataAnnotations;
using Geta.Optimizely.Categories.DataAnnotations;
using Geta.Optimizely.Categories.Web.Models.Categories;

namespace Geta.Optimizely.Categories.Web.Models.Pages;

/// <summary>
/// An item of a PropertyList on <see cref="CategoryTestPage"/>. Its class isn't a content type, so the
/// picker gets the property's [AllowedTypes] from the editor configuration instead of the owner content type.
/// </summary>
public class CategoryLinkItem
{
    [Display(Name = "Title", Order = 10)]
    public virtual string? Title { get; set; }

    [Categories]
    [AllowedTypes(typeof(BusinessAreaCategory))]
    [Display(Name = "Business areas (AllowedTypes)", Order = 20)]
    public virtual IList<ContentReference>? BusinessAreas { get; set; }
}

[PropertyDefinitionType]
public class CategoryLinkItemProperty : PropertyList<CategoryLinkItem>
{
}
