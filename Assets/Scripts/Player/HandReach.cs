using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;
namespace Stay_Home
{
    public class HandReach : MonoBehaviour
    {
           [SerializeField] TwoBoneIKConstraint ik;
        [SerializeField] Transform ikTarget, handBone;
        Transform follow;

        void LateUpdate() { if (follow) ikTarget.SetPositionAndRotation(follow.position, follow.rotation); }

        IEnumerator Tween(Transform to, float w0, float w1, float time)
        {
            follow = null;
            Vector3 p0 = ikTarget.position; Quaternion r0 = ikTarget.rotation;
            for (float t = 0f; t < 1f; t += Time.deltaTime / time)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                ikTarget.SetPositionAndRotation(Vector3.Lerp(p0, to.position, k), Quaternion.Slerp(r0, to.rotation, k));
                ik.weight = Mathf.Lerp(w0, w1, k);
                yield return null;
            }
            ik.weight = w1; follow = to;   // stays glued to moving things (door handle)
        }

        public IEnumerator Engage(Transform p)
        {
            ikTarget.SetPositionAndRotation(handBone.position, handBone.rotation);
            return Tween(p, 0f, 1f, 0.35f);
        }
        public IEnumerator MoveTo(Transform p, float time) => Tween(p, 1f, 1f, time);
        public IEnumerator Release()
        {
            follow = null;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f)
            { ik.weight = 1f - Mathf.SmoothStep(0f, 1f, t); yield return null; }
            ik.weight = 0f;
        }

       public void ReleaseHand()
        {
            StartCoroutine(Release());
        }
    }
    }
