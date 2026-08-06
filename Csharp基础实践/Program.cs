using System.Collections;
using System.Numerics;

namespace Csharp基础实践
{
    #region 2.多个场景控制
    enum E_SceneType
    {
        /// <summary>
        /// 开始界面
        /// </summary>
        Begin,
        /// <summary>
        /// 游戏界面
        /// </summary>
        Game,
        /// <summary>
        /// 结束界面
        /// </summary>
        End,
    }

    #endregion

    #region 4.2 格子类型枚举和格子结构体
    enum E_Grid_Type
    {
        /// <summary>
        /// 普通格子
        /// </summary>
        Normal,
        /// <summary>
        /// 炸弹
        /// </summary>
        Boom,
        /// <summary>
        /// 暂停
        /// </summary>
        Pause,
        /// <summary>
        /// 时空隧道
        /// </summary>
        Tunnel,
    }

    struct Vertor2
    {
        public int x;
        public int y;
        public Vertor2(int x,int y){
            this.x = x;
            this.y = y;
        }
    }

    struct Grid
    {
        public E_Grid_Type type;
        public Vertor2 pos;
        public Grid(int x,int y,E_Grid_Type type)
        {
            pos.x = x;
            pos.y = y;
            this.type = type;
        }
        //画格子
        public void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            switch (type)
            {
                case E_Grid_Type.Normal:
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("□");
                    break;
                case E_Grid_Type.Boom:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("●");
                    break;
                case E_Grid_Type.Pause:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("■");
                    break;
                case E_Grid_Type.Tunnel:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("¤");
                    break;
            }
        }

    }

    #endregion

    #region 4.3 绘制地图
    struct Map
    {
        public Grid[] grids;
        public Map(int x,int y, int num)
        {
            grids = new Grid[num];

            int indexX = 0;
            int indexY = 0;
            int stepNUm = 2;

            Random r = new Random();
            int randwmNum;
            for (int i = 0; i < num; i++)
            {
                //设置格子类型
                randwmNum = r.Next(0, 101);
                if (randwmNum < 85 || i == 0 || i == num - 1)
                {
                    grids[i].type = E_Grid_Type.Normal;
                }
                else if (randwmNum >=85 && randwmNum < 90)
                {
                    grids[i].type = E_Grid_Type.Boom;
                }
                else if(randwmNum >=90 && randwmNum <95)
                {
                    grids[i].type = E_Grid_Type.Pause;
                }
                else
                {
                    grids[i].type = E_Grid_Type.Tunnel;
                }
                //设置格子位置
                grids[i].pos = new Vertor2(x, y); 
                
                if(indexX == 10)
                {
                    ++indexY;
                    y++;
                    if(indexY == 2)
                    {
                        indexX = 0;
                        indexY = 0;
                        stepNUm = -stepNUm;
                    }

                }
                else
                {
                    x += stepNUm;
                    ++indexX;
                }
            }
        }

        public void Draw()
        {
            for (int i = 0; i < grids.Length; i++)
            {
                grids[i].Draw();
            }
        }
    }

    #endregion

    #region 4.4 绘制玩家
    enum E_PlayerType
    {
        /// <summary>
        /// 玩家
        /// </summary>
        Player,
        /// <summary>
        /// 电脑
        /// </summary>
        Computer,
    }

    struct Player
    {
        public E_PlayerType type;
        public int nowIndex;
        public bool isPause;//是否属于暂停状态
        public Player(int index,E_PlayerType type)
        {
            nowIndex = index;
            this.type = type;
            isPause = false;
        }

        public void Draw(Map mapInfo)
        {
            Grid grid = mapInfo.grids[nowIndex];
            Console.SetCursorPosition(grid.pos.x, grid.pos.y);
            switch (type)
            {
                case E_PlayerType.Player:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("★");
                    break;
                case E_PlayerType.Computer:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.Write("▲");
                    break;
            }
        }

    }

    #endregion

    internal class Program
    {
        #region 1.控制台基础设置
        static void SceneSetup(int w,int h)
        {
            //隐藏光标
            Console.CursorVisible = false;
            //舞台大小
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w, h);
        }
        #endregion

        #region 3.开始场景相关 和 5.结束场景相关
        static void BeginOrEndScene(int w,int h,ref E_SceneType nowSceneType)
        {
            //标题
            Console.SetCursorPosition(nowSceneType == E_SceneType.Begin ? w / 2 - 3 : w / 2 - 4, 8);
            Console.Write(nowSceneType == E_SceneType.Begin ? "飞行棋" : "游戏结束");

            //选项
            int nowSelIndex = 0;//开始/退出游戏选项的标识

            bool isQuitBegin = false;//退出开始界面循环的标识
            while (true)
            {
                isQuitBegin = false;
                //开始游戏
                Console.SetCursorPosition(nowSceneType == E_SceneType.Begin ? w / 2 - 4 : w / 2 - 5, 13);
                Console.ForegroundColor = nowSelIndex == 0 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write(nowSceneType == E_SceneType.Begin ? "开始游戏" : "回到主菜单");
                //退出游戏
                Console.SetCursorPosition(w / 2 - 4, 15);
                Console.ForegroundColor = nowSelIndex == 1 ? ConsoleColor.Red : ConsoleColor.White;
                Console.Write("退出游戏");

                //检测输入

                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        --nowSelIndex;
                        if (nowSelIndex < 0)
                            nowSelIndex = 0;
                        break;
                    case ConsoleKey.S:
                        ++nowSelIndex;
                        if (nowSelIndex > 1)
                            nowSelIndex = 1;
                        break;
                    case ConsoleKey.J:
                        if(nowSelIndex == 0)
                        {
                            //进入游戏
                            //改变当前场景id
                            nowSceneType = E_SceneType.Game;
                            //退出循环
                            isQuitBegin = true;
                        }
                        else
                        {
                            //退出游戏
                            Environment.Exit(0);                         
                        }
                        break;
                }
                if (isQuitBegin)
                    break;
            }


        }
        #endregion

        #region 4.1 固定不变的基本信息
        static void DrawWall(int w,int h)
        {
            //画墙
            Console.ForegroundColor = ConsoleColor.Red;
            //横墙
            for (int i = 0; i < w; i += 2)
            {
                //上
                Console.SetCursorPosition(i, 0);
                Console.Write("■");
                //下
                Console.SetCursorPosition(i, h - 1);
                Console.Write("■");
                //中下
                Console.SetCursorPosition(i, h - 6);
                Console.Write("■");
                //中上
                Console.SetCursorPosition(i, h - 11);
                Console.Write("■");
            }
            //竖墙
            for (int i = 0; i < h; i++)
            {
                //左墙
                Console.SetCursorPosition(0, i);
                Console.Write("■");
                //右墙
                Console.SetCursorPosition(w - 2, i);
                Console.Write("■");
            }
            //文字信息
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(2, h - 10);
            Console.Write("□：普通格子");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(2, h - 9);
            Console.Write("■：暂停，一回合不动");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(26, h - 9);
            Console.Write("●：炸弹，倒退5格");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(2, h - 8);
            Console.Write("¤：时空隧道，随即倒退、暂停、换位置");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(2, h - 7);
            Console.Write("★：玩家");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.SetCursorPosition(12, h - 7);
            Console.Write("▲：电脑");

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.SetCursorPosition(22, h - 7);
            Console.Write("◎：玩家电脑重合");

            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(2, h - 5);
            Console.Write("按任意键开始扔骰子");
        }

        #endregion

        #region 4.4 绘制玩家
        static void DrawPlayer(Player player,Player computer,Map map)
        {
            if(player.nowIndex == computer.nowIndex)
            {
                Grid grid = map.grids[player.nowIndex];
                Console.SetCursorPosition(grid.pos.x, grid.pos.y);
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("◎");
            }
            else
            {
                player.Draw(map);
                computer.Draw(map);
            }
        }

        #endregion

        #region 4.5 游戏场景逻辑循环
        static void ClearInfo(int h)
        {
            Console.SetCursorPosition(2, h - 5);
            Console.Write("                                  ");
            Console.SetCursorPosition(2, h - 4);
            Console.Write("                                  ");
            Console.SetCursorPosition(2, h - 3);
            Console.Write("                                  ");
            Console.SetCursorPosition(2, h - 2);
            Console.Write("                                  ");
        }

        static bool RandomMove(int w,int h,ref Player p,ref Player otherp,Map map)
        {
            //每进来一次擦除一次信息
            ClearInfo(h);

            //输出信息前根据当前对象选择颜色
            Console.ForegroundColor = p.type == E_PlayerType.Player ? ConsoleColor.Cyan : ConsoleColor.Magenta;

            //判断玩家是否暂停
            if (p.isPause)
            {
                Console.SetCursorPosition(2, h - 5);
                Console.Write("{0}处于暂停点，跳过一回合", p.type == E_PlayerType.Player ? "你" : "电脑");
                Console.SetCursorPosition (2, h - 4);
                Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");

                p.isPause = false;
                return false;
            }


            //改变玩家位置
            Random r = new Random();
            int randomNum = r.Next(1, 7);
            p.nowIndex += randomNum;

            //打印玩家扔出的点数
            Console.SetCursorPosition(2, h - 5);
            Console.Write("{0}扔出的点数为：{1}", p.type == E_PlayerType.Player ? "你" : "电脑", randomNum);

            //判断是否到达终点
            if(p.nowIndex >= map.grids.Length - 1)
            {
                //到达终点
                p.nowIndex = map.grids.Length - 1;//防止越界
                Console.SetCursorPosition(2, h - 4);
                if(p.type == E_PlayerType.Player)
                {
                    Console.Write("恭喜你，你率先到达终点");
                }
                else
                {
                    Console.Write("很遗憾，电脑率先到达终点");
                }
                Console.SetCursorPosition(2, h - 3);
                Console.Write("请按任意键结束游戏");
                return true;
            }
            else
            {
                //没到终点
                Grid grid = map.grids[p.nowIndex];
                //判断踩到的格子
                switch (grid.type)
                {
                    case E_Grid_Type.Normal:
                        Console.SetCursorPosition(2,h - 4);
                        Console.Write("{0}到达了一个安全位置", p.type == E_PlayerType.Player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        break;
                    case E_Grid_Type.Boom:
                        p.nowIndex -= 5;
                        if (p.nowIndex < 0)
                            p.nowIndex = 0;
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}踩到了炸弹，退后5格", p.type == E_PlayerType.Player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        break;
                    case E_Grid_Type.Pause:
                        p.isPause = true;
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}到达了暂停点，跳过一回合", p.type == E_PlayerType.Player ? "你" : "电脑");
                        Console.SetCursorPosition(2, h - 3);
                        Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        break;
                    case E_Grid_Type.Tunnel:
                        randomNum = r.Next(1, 91);
                        Console.SetCursorPosition(2, h - 4);
                        Console.Write("{0}踩到了时空隧道", p.type == E_PlayerType.Player ? "你" : "电脑");
                        if (randomNum <= 30)
                        {
                            p.nowIndex -= 5;
                            if (p.nowIndex < 0)
                                p.nowIndex = 0;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("{0}踩到了炸弹，退后5格", p.type == E_PlayerType.Player ? "你" : "电脑");
                            Console.SetCursorPosition(2, h - 2);
                            Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");

                        }
                        else if(randomNum > 30 && randomNum <= 60)
                        {
                            p.isPause = true;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("{0}到达了暂停点，跳过一回合", p.type == E_PlayerType.Player ? "你" : "电脑");
                            Console.SetCursorPosition(2, h - 2);
                            Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        }
                        else
                        {
                            //交换玩家位置
                            int tmp = p.nowIndex;
                            p.nowIndex = otherp.nowIndex;
                            otherp.nowIndex = tmp;
                            Console.SetCursorPosition(2, h - 3);
                            Console.Write("交换位置！{0}和{1}互换位置", p.type == E_PlayerType.Player ? "你" : "电脑", p.type == E_PlayerType.Player ? "电脑" : "你");
                            Console.SetCursorPosition(2, h - 2);
                            Console.Write("请按任意键，让{0}开始扔骰子", p.type == E_PlayerType.Player ? "电脑" : "你");
                        }
                        break;
                }
            }

            return false;//默认没有结束
        }

        //主循环封装
        static bool Gaming(ref bool isGameOver,int w,int h,ref Player p,ref Player otherp,Map map)
        {
            //检测输入
            Console.ReadKey(true);
            //扔骰子
            isGameOver = RandomMove(w, h, ref p, ref otherp, map);
            //绘制地图
            map.Draw();
            //绘制玩家
            DrawPlayer(p, otherp, map);
            //判断是否结束游戏
            if (isGameOver)
                return true;
            return false;
        }
        #endregion

        #region 4.游戏场景相关
        static void GameScene(int w,int h,ref E_SceneType nowSceneType)
        {
            //固定不变的基本信息
            DrawWall(w, h);

            ////测试格子
            //Grid test = new Grid(5,5,E_Grid_Type.Tunnel);
            //test.Draw();
            
            //绘制地图
            Map map = new Map(14, 3, 80);
            map.Draw();

            //绘制玩家
            Player player = new Player(0,E_PlayerType.Player);
            Player computer = new Player(0, E_PlayerType.Computer);
            //player.Draw(map);
            //computer.Draw(map);
            DrawPlayer(player, computer, map);

            #region 4.5 游戏场景逻辑循环
            //游戏主循环
            bool isGameOver = false;
            while (true)
            {

                ////检测输入
                //Console.ReadKey(true);
                ////扔骰子
                //isGameOver = RandomMove(w, h, ref player, ref computer, map);
                ////绘制地图
                //map.Draw();
                ////绘制玩家
                //DrawPlayer(player, computer, map);
                //判断是否结束游戏

                if (Gaming(ref isGameOver, w, h, ref player, ref computer, map) || Gaming(ref isGameOver, w, h, ref computer, ref player, map))
                {
                    Console.SetCursorPosition(2, h - 5);
                    Console.ReadKey(true);
                    nowSceneType = E_SceneType.End;
                    break;
                }
                    
                

                   
            }
            #endregion
        }
        #endregion

        static void Main(string[] args)
        {
            #region 1.控制台基础设置
            int w = 50;
            int h = 30;
            SceneSetup(w, h);
            #endregion

            #region 2.多个场景控制
            E_SceneType nowSceneType = E_SceneType.Begin;

            while (true)
            {
                switch (nowSceneType)
                {
                    case E_SceneType.Begin:
                        Console.Clear();
                        BeginOrEndScene(w, h, ref nowSceneType);
                        break;
                    case E_SceneType.Game:
                        Console.Clear();
                        GameScene(w, h,ref nowSceneType);
                        break;
                    case E_SceneType.End:
                        Console.Clear();
                        BeginOrEndScene(w, h, ref nowSceneType);
                        break;
                }
            }

            #endregion


        }


    }
}
