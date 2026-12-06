using System;

public abstract class baseEntity
{


    public Guid Id { get; set; } = Guid.NewGuid();



}

public abstract class basetableEntity : baseEntity
{

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    //utcnow ==>> dynamic based on the place 

    public DateTime? ModifiedAt { get; set; }

    public string? ModifiedBy { get; set; }
    public string? UpdatedBy { get; set; }

}
