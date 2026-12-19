"""Print the serialized render state of every pass of every shader (blend, ZWrite, ZTest, cull,
stencil, colour mask). UnityPy's text export (dump_shaders.py) leaves out Blend, so check here.
Property-bound states are shown as [_Prop].

usage: ../external-tools/venv/bin/python tools/shader_states.py <folder or file> [...] > ../reference/shaders_src/_states.txt
"""
import sys
import UnityPy

BLEND = "Zero One DstColor SrcColor OneMinusDstColor SrcAlpha OneMinusSrcColor DstAlpha OneMinusDstAlpha SrcAlphaSaturate OneMinusSrcAlpha".split()
CMP = "Disabled Never Less Equal LEqual Greater NotEqual GEqual Always".split()
CULL = "Off Front Back".split()
OP = "Keep Zero Replace IncrSat DecrSat Invert IncrWrap DecrWrap".split()


def v(x, names=None):
    if x.name and x.name != "<noninit>":
        return f"[{x.name}]"
    n = int(x.val) if float(x.val).is_integer() else x.val
    return names[n] if names and isinstance(n, int) and 0 <= n < len(names) else str(n)


def main():
    seen = set()
    for src in sys.argv[1:]:
        for o in UnityPy.load(src).objects:
            if o.type.name != "Shader":
                continue
            try:
                pf = o.read().m_ParsedForm
            except Exception:
                continue
            for si, ss in enumerate(pf.m_SubShaders):
                for pi, p in enumerate(ss.m_Passes):
                    st = p.m_State
                    rt = st.rtBlend0
                    line = (f"{pf.m_Name} | sub{si} pass{pi} {st.m_Name or ''} | Blend {v(rt.srcBlend, BLEND)} {v(rt.destBlend, BLEND)}"
                            f", {v(rt.srcBlendAlpha, BLEND)} {v(rt.destBlendAlpha, BLEND)} | ColorMask {v(rt.colMask)}"
                            f" | ZWrite {v(st.zWrite)} ZTest {v(st.zTest, CMP)} Cull {v(st.culling, CULL)}"
                            f" | Stencil ref {v(st.stencilRef)} comp {v(st.stencilOp.comp, CMP)} pass {v(st.stencilOp.pass_, OP)} zfail {v(st.stencilOp.zFail, OP)}")
                    if line not in seen:
                        seen.add(line)
                        print(line)


if __name__ == "__main__":
    main()
