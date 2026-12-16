using TMPro;
using UnityEngine;

// Bounces each letter up and down in a left-to-right wave.
[RequireComponent(typeof(TMP_Text))]
public class TextLetterShake : MonoBehaviour
{
    [SerializeField] float amplitude = 6f;
    [SerializeField] float speed = 8f;
    [SerializeField] float letterDelay = 0.12f;
    [SerializeField] bool useUnscaledTime = true;

    TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        if (text == null)
            text = GetComponent<TMP_Text>();
    }

    void OnDisable()
    {
        if (text != null)
            text.ForceMeshUpdate();
    }

    void LateUpdate()
    {
        if (text == null)
            return;

        text.ForceMeshUpdate();
        TMP_TextInfo info = text.textInfo;
        if (info == null)
            return;

        float time = useUnscaledTime ? Time.unscaledTime : Time.time;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = info.characterInfo[i];
            if (!charInfo.isVisible)
                continue;

            float y = Mathf.Sin((time - i * letterDelay) * speed) * amplitude;
            Vector3 offset = new Vector3(0f, y, 0f);

            int vertexIndex = charInfo.vertexIndex;
            Vector3[] verts = info.meshInfo[charInfo.materialReferenceIndex].vertices;
            verts[vertexIndex + 0] += offset;
            verts[vertexIndex + 1] += offset;
            verts[vertexIndex + 2] += offset;
            verts[vertexIndex + 3] += offset;
        }

        for (int i = 0; i < info.meshInfo.Length; i++)
        {
            TMP_MeshInfo meshInfo = info.meshInfo[i];
            if (meshInfo.mesh == null)
                continue;

            meshInfo.mesh.vertices = meshInfo.vertices;
            text.UpdateGeometry(meshInfo.mesh, i);
        }
    }
}
