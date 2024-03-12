using UnityEngine;

public interface PointDraw
{
    public Vector2 PosPoint();
    public Vector2 PosHand();
    public StateMouse StateDraw();
    public string id { get; set; }
    public string idConnect { get; set; }
    public bool pointContinueDraw { get; set; }
    public void DesTroy();
    public void AnimPintContinueDraw();
    public void KillAnimPoint();
    public void AnimHint();
    public void KillAnimHint();
}