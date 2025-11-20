//*****************************************************************************
//** 52. N-Queens II                                                leetcode **
//*****************************************************************************
//** Queens march in silence across the board’s dark sea,                    **
//** Each move a whispered promise of where they cannot be.                  **
//** With columns and diagonals guarded, the paths grow clean and few        **
//** Until the final placement says, 'only one way through.'                 **
//*****************************************************************************

static void dfs(int i, int n, bool cols[10], bool dg[20], bool udg[20], int *ans)
{
    if (i == n) {
        (*ans)++;
        return;
    }

    for (int j = 0; j < n; ++j) {
        int a = i + j;
        int b = i - j + n;

        if (cols[j] || dg[a] || udg[b]) continue;

        cols[j] = dg[a] = udg[b] = true;
        dfs(i + 1, n, cols, dg, udg, ans);
        cols[j] = dg[a] = udg[b] = false;
    }
}

int totalNQueens(int n)
{
    bool cols[10] = {0};
    bool dg[20]   = {0};
    bool udg[20]  = {0};
    int ans = 0;

    dfs(0, n, cols, dg, udg, &ans);
    return ans;
}

/*
int totalNQueens(int n) {
    bool cols[10] = {0};
    bool diagonal[20] = {0};
    bool otherDiagonal[20] = {0};
    int ans = 0;

    void dfs(int i)
    {
        if(i == n)
        {
            ans++;
            return;
        }

        for(int j = 0; j < n; j++)
        {
            int a = i + j;
            int b = i - j + n;

            if(cols[j] || diagonal[a] || otherDiagonal[b])
                continue;

            cols[j] = diagonal[a] = otherDiagonal[b] = true;
            dfs(i + 1);
            cols[j] = diagonal[a] = otherDiagonal[b] = false;
        }
    }

    dfs(0);
    return ans;
}
*/