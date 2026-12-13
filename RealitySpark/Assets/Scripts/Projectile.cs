using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Projectile : MonoBehaviour
    {
        public Transform A;
        public Transform B;
        public Transform Control;

        private Vector3 evaluate(float t)
        {
            Vector3 ac = Vector3.Lerp(A.position, Control.position, t);
            Vector3 bc = Vector3.Lerp(B.position, Control.position, t);
            return Vector3.Lerp(ac, bc, t);
        }

        private void OnDrawGizmos()
        {
            if (A != null || B == null || Control == null)
            {
                return;
            }

            for (int i = 0; i < 20; i++)
            {
                Gizmos.DrawWireSphere(evaluate(i / 20f), 0.1f);
            }
        }
}
