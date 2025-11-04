using Newtonsoft.Json;

namespace KickLib.Api.Unofficial.Models.Response.v1.Drops;

public class CampaignsResponse
{
    [JsonProperty(PropertyName = "data")]
    public ICollection<Campaign> Data;
    
    [JsonProperty(PropertyName = "message")]
    public string Message;
}

public class Campaign
{
    [JsonProperty(PropertyName = "category")]
    public Category Category { get; set; }
    
    // Todo: Retrieve correct data type
    // [JsonProperty(PropertyName = "channels")]
    // public ICollection<Channels> Channels { get; set; }
    
    [JsonProperty(PropertyName = "connect_url")]
    public string ConnectUrl { get; set; }
    
    [JsonProperty(PropertyName = "created_at")]
    public DateTime CreatedAt { get; set; }
    
    [JsonProperty(PropertyName = "ends_at")]
    public DateTime EndsAt { get; set; }
    
    [JsonProperty(PropertyName = "id")]
    public string Id { get; set; }
    
    [JsonProperty(PropertyName = "name")]
    public string Name { get; set; }
    
    [JsonProperty(PropertyName = "organization")]
    public Organization organization { get; set; }
    
    [JsonProperty(PropertyName = "rewards")]
    public ICollection<Reward> Rewards { get; set; }
    
    [JsonProperty(PropertyName = "rule")]
    public Rule Rule { get; set; }
    
    [JsonProperty(PropertyName = "starts_at")]
    public DateTime StartsAt { get; set; }

    [JsonProperty(PropertyName = "status")]
    public string Status { get; set; }

    [JsonProperty(PropertyName = "updated_at")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty(PropertyName = "url")]
    public string Url { get; set; }
}

public class Organization
{
    [JsonProperty(PropertyName = "id")]
    public string Id { get; set; }
    
    [JsonProperty(PropertyName = "name")]
    public string Name { get; set; }
    
    [JsonProperty(PropertyName = "url")]
    public string Url { get; set; }
}
    
public class Reward
{
    [JsonProperty(PropertyName = "category_id")]
    public int CategoryId { get; set; }
    
    [JsonProperty(PropertyName = "id")]
    public string Id { get; set; }
    
    [JsonProperty(PropertyName = "image_url")]
    public string ImageUrl { get; set; }
    
    [JsonProperty(PropertyName = "name")]
    public string Name { get; set; }
    
    [JsonProperty(PropertyName = "organization_id")]
    public string organizationId { get; set; }
    
    [JsonProperty(PropertyName = "required_units")]
    public int RequiredUnits { get; set; }
}
    
public class Rule
{
    [JsonProperty(PropertyName = "id")]
    public int Id { get; set; }
    
    [JsonProperty(PropertyName = "name")]
    public string Name { get; set; }
}

public class Category
{
    [JsonProperty(PropertyName = "id")]
    public int Id { get; set; }
        
    [JsonProperty(PropertyName = "image_url")]
    public string ImageUrl { get; set; }
        
    [JsonProperty(PropertyName = "name")]
    public string Name { get; set; }
        
    [JsonProperty(PropertyName = "slug")]
    public string Slug { get; set; }
}