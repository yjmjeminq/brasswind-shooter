using UnityEngine;

namespace Brasswind
{
    public readonly struct FlightInput
    {
        public readonly Vector2 Move;
        public readonly bool Fire;
        public readonly bool Charge;
        public readonly bool Bomb;

        public FlightInput(Vector2 move, bool fire = false, bool charge = false, bool bomb = false)
        {
            Move = Vector2.ClampMagnitude(move, 1f);
            Fire = fire;
            Charge = charge;
            Bomb = bomb;
        }

        public static FlightInput ReadKeyboard()
        {
            var horizontal = Axis(KeyCode.RightArrow, KeyCode.D, KeyCode.LeftArrow, KeyCode.A);
            var vertical = Axis(KeyCode.UpArrow, KeyCode.W, KeyCode.DownArrow, KeyCode.S);
            return new FlightInput(new Vector2(horizontal, vertical), Input.GetKey(KeyCode.Z),
                Input.GetKey(KeyCode.X), Input.GetKeyDown(KeyCode.C));
        }

        private static int Axis(KeyCode positive, KeyCode positiveAlt, KeyCode negative, KeyCode negativeAlt)
        {
            return (Input.GetKey(positive) || Input.GetKey(positiveAlt) ? 1 : 0)
                - (Input.GetKey(negative) || Input.GetKey(negativeAlt) ? 1 : 0);
        }
    }
}
