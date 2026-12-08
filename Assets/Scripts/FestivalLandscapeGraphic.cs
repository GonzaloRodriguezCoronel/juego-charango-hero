using UnityEngine;
using UnityEngine.UI;

// Montanas estilizadas de Bolivia, dibujadas como vertices UI sin archivos externos.
// Solo se usan en el menu principal, no modifica las montanas 3D de la partida.
public class FestivalLandscapeGraphic : Graphic
{
    void Tri(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color color)
    {
        int k=vh.currentVertCount;
        UIVertex v=UIVertex.simpleVert; v.color=color;
        v.position=a; vh.AddVert(v); v.position=b; vh.AddVert(v); v.position=c; vh.AddVert(v);
        vh.AddTriangle(k,k+1,k+2);
    }
    void Recta(VertexHelper vh,float x,float y,float w,float h,Color color)
    {
        Tri(vh,new Vector2(x,y),new Vector2(x+w,y),new Vector2(x+w,y+h),color);
        Tri(vh,new Vector2(x,y),new Vector2(x+w,y+h),new Vector2(x,y+h),color);
    }
    void Mont(VertexHelper vh, float x,float y,float w,float h,Color baseColor,bool nieve)
    {
        Tri(vh,new Vector2(x-w/2,y),new Vector2(x+w/2,y),new Vector2(x,y+h),baseColor);
        if(nieve)
        {
            float level=y+h*.73f;
            Tri(vh,new Vector2(x-w*.13f,level),new Vector2(x+w*.13f,level),new Vector2(x,y+h),new Color(.75f,.81f,.84f));
        }
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r=GetPixelAdjustedRect(); float w=r.width,h=r.height; Vector2 origin=r.min;
        // Coordinates in normalized 1600x900 space, then scaled into the canvas.
        float sx=w/1600f,sy=h/900f;
        void T(float ax,float ay,float bx,float by,float cx,float cy,Color color)
        {
            Tri(vh,origin+new Vector2(ax*sx,ay*sy),origin+new Vector2(bx*sx,by*sy),origin+new Vector2(cx*sx,cy*sy),color);
        }
        void R(float x,float y,float ww,float hh,Color color)
        { Recta(vh,origin.x+x*sx,origin.y+y*sy,ww*sx,hh*sy,color); }
        // Sunset horizon and layered mountains.
        T(0,0,1600,0,950,630,new Color(.25f,.16f,.19f));
        T(1600,0,1600,700,600,0,new Color(.17f,.14f,.23f));
        for(int i=0;i<12;i++)
        {
            float x=i*145-100;
            float height=180+(((i*29)%5)*44);
            T(x,270,x+360,270,x+180,270+height,new Color(.23f,.25f,.32f));
        }
        T(40,260,690,260,370,590,new Color(.29f,.30f,.34f));
        T(270,445,370,590,470,445,new Color(.70f,.76f,.78f));
        T(510,265,1030,265,790,575,new Color(.28f,.29f,.34f));
        T(720,460,790,575,855,460,new Color(.70f,.76f,.78f));
        T(990,260,1450,260,1220,620,new Color(.30f,.28f,.32f));
        T(1140,490,1220,620,1300,490,new Color(.71f,.78f,.80f));
        T(1320,270,1640,270,1480,555,new Color(.27f,.29f,.35f));
        T(1420,450,1480,555,1540,450,new Color(.70f,.77f,.79f));
        // Layered foreground silhouettes and a festival stage with light bulbs.
        for(int i=0;i<10;i++)
        {
            int q=(i*67)%4;
            T(i*215-135,0,i*215+235,0,i*215+65,130+q*50,new Color(.055f,.07f,.12f));
        }
        R(205,270,1190,18,new Color(.06f,.07f,.11f));
        for(int i=0;i<9;i++) R(245+i*132,246,11,52,new Color(.11f,.12f,.17f));
        for(int i=0;i<9;i++)
        {
            float x=260+i*135;
            // diamond-shaped bulbs using two triangles
            Color bulb=new Color(.66f,.45f,.20f);
            T(x,259,x+15,272,x,285,bulb); T(x,259,x-15,272,x,285,bulb);
        }
        R(220,288,12,260,new Color(.075f,.10f,.16f));
        R(1370,288,12,260,new Color(.075f,.10f,.16f));
    }
}
