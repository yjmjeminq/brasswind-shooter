using UnityEngine;

namespace Brasswind
{
    public sealed class PlayerPilot : MonoBehaviour
    {
        private const float Padding = 0.34f;
        private float nextShot;
        public Vector2 Position => transform.position;

        public void Advance(FlightInput input, float delta, BattleWorld world)
        {
            transform.position = Playfield.Clamp(Position + input.Move * (7.2f * delta), Padding);
            nextShot -= delta;
            if (!input.Fire || nextShot > 0f) return;

            nextShot = 0.14f;
            world.Fire(Position + Vector2.right * 0.45f, Vector2.right, 18f, true, 1);
        }
    }
}
