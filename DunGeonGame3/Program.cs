using System;
using System.Collections.Generic;

namespace DungeonGame2
{
    public struct GameData // 스테이지 정보 저장 구조체
    {
        public string stageName; // 스테이지 이름
        public int dungeonCount; // 몬스터 개수

        public GameData(string name, int count)
        {
            stageName = name;   // 이름 저장
            dungeonCount = count; // 몬스터 수 저장
        }
    }

    public class Monster // 몬스터 클래스
    {
        public int hp = 100; // 체력
        public int r; // 위치 (행)
        public int c; // 위치 (열)
    }

    public class Player // 플레이어 클래스
    {
        public int power = 50; // 공격력
        public int pr; // 위치 r
        public int pc; // 위치 c

        public void Attack(Monster m) // 공격 함수
        {
            m.hp -= power; // 몬스터 체력 감소
            Console.WriteLine($"몬스터 HP: {m.hp}"); // 출력
        }
    }

    public class Map // 맵 클래스
    {
        int rows;
        int cols;

        char[,] map =
        {
            { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' },
            { '#','P',' ',' ',' ',' ',' ',' ',' ','M',' ',' ',' ',' ','#' },
            { '#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#' },
            { '#',' ',' ',' ',' ',' ',' ',' ',' ','M',' ',' ',' ',' ','#' },
            { '#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#' },
            { '#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#' },
            { '#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#' },
            { '#',' ','M',' ',' ',' ','M',' ','M',' ',' ',' ',' ',' ','#' },
            { '#',' ',' ','M',' ',' ',' ','M',' ',' ',' ',' ',' ',' ','#' },
            { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#' }
        };

        public Map()
        {
            rows = map.GetLength(0); // 행 길이 저장
            cols = map.GetLength(1); // 열 길이 저장
        }

        public int GetRows() => rows; // 행 반환
        public int GetCols() => cols; // 열 반환

        public char GetTile(int r, int c) // 타일 읽기
        {
            return map[r, c];
        }

        public void SetTile(int r, int c, char value) // 타일 수정
        {
            map[r, c] = value;
        }

        public void PrintMap() // 맵 출력
        {
            for (int r = 0; r < rows; r++) // 행 반복
            {
                for (int c = 0; c < cols; c++) // 열 반복
                {
                    Console.Write(map[r, c]); // 문자 출력
                }
                Console.WriteLine(); // 줄바꿈
            }
        }

        public (int, int) FindPlayerPosition() // 플레이어 위치 찾기
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (map[r, c] == 'P') // P 찾으면
                        return (r, c); // 좌표 반환
                }
            }
            return (-1, -1); // 없으면 -1
        }
    }

    public class DungeonGame // 게임 클래스
    {
        Map stage = new Map(); // 맵 생성
        Player player = new Player(); // 플레이어 생성

        List<Monster> monsters = new List<Monster>(); // 몬스터 리스트

        Dictionary<string, (int, int)> moveDir = new Dictionary<string, (int, int)>()
        {
            {"L",(0,-1)},
            {"R",(0,1)},
            {"U",(-1,0)},
            {"D",(1,0)}
        };

        public void Gameplay()
        {
            //  몬스터 리스트 생성
            for (int r = 0; r < stage.GetRows(); r++)
            {
                for (int c = 0; c < stage.GetCols(); c++)
                {
                    if (stage.GetTile(r, c) == 'M') // M 찾으면
                    {
                        Monster m = new Monster(); // 몬스터 생성
                        m.r = r; // 위치 저장
                        m.c = c;
                        monsters.Add(m); // 리스트 추가
                    }
                }
            }

            // 플레이어 위치 찾기
            var pos = stage.FindPlayerPosition();
            player.pr = pos.Item1;
            player.pc = pos.Item2;

            while (true) // 게임 루프
            {
                Console.Clear(); // 화면 초기화
                stage.PrintMap(); // 맵 출력

                string cmd = Console.ReadLine(); // 입력

                //  이동 처리
                if (moveDir.ContainsKey(cmd))
                {
                    int R = player.pr + moveDir[cmd].Item1; // 이동할 r
                    int C = player.pc + moveDir[cmd].Item2; // 이동할 c

                    if (stage.GetTile(R, C) == '#') // 벽이면
                    {
                        Console.WriteLine("이동 불가");
                        continue;
                    }

                    stage.SetTile(player.pr, player.pc, ' '); // 이전 위치 지우기
                    player.pr = R; // 위치 변경
                    player.pc = C;
                    stage.SetTile(player.pr, player.pc, 'P'); // 새 위치 표시
                }

                //  공격 처리
                if (cmd == "Q")
                {
                    for (int i = 0; i < monsters.Count; i++)
                    {
                        Monster m = monsters[i]; // 몬스터 꺼냄

                        int dist = Math.Abs(player.pr - m.r) + Math.Abs(player.pc - m.c); // 거리 계산

                        if (dist == 1) // 1칸 거리
                        {
                            player.Attack(m); // 공격

                            if (m.hp <= 0) // 죽으면
                            {
                                Console.WriteLine("몬스터 처치!");
                                stage.SetTile(m.r, m.c, ' '); // 맵에서 제거
                                monsters.RemoveAt(i); // 리스트 제거
                                i--; // 인덱스 보정
                            }
                        }
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DungeonGame game = new DungeonGame(); // 게임 생성
            game.Gameplay(); // 실행
        }
    }
}