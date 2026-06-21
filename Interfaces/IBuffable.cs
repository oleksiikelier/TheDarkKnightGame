namespace TheDarkKnight.Interfaces;

public enum BuffType
{
    Attack,
    Health,
    Speed
}

public interface IBuffable
{
    public bool IsAttackBuffed { get; set; }
    public bool IsSpeedBuffed { get; set; }
    
    public BuffType CurrentBuff { get; set; }
    
    public void ApplyBuff(BuffType buffType);

}