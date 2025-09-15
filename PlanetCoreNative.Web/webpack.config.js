// <binding BeforeBuild='Run - Development' />
const path = require('path');

module.exports = {
    mode: 'development',
    entry: {
        app: { import: './Scripts/App_TS.ts', filename: './App_TS.js' },
        models: { import: './Scripts/Models_TS.ts', filename: './Models_TS.js' },
        pools_create: { import: './Scripts/Pools/Create_TS.ts', filename: './Pools/Create_TS.js' },
        pools_details: { import: './Scripts/Pools/Details_TS.ts', filename: './Pools/Details_TS.js' },
        liquidity_myliquidity: { import: './Scripts/Liquidity/MyLiquidity_TS.ts', filename: './Liquidity/MyLiquidity_TS.js' },
        liquidity_add: { import: './Scripts/Liquidity/Add_TS.ts', filename: './Liquidity/Add_TS.js' },
        liquidity_remove: { import: './Scripts/Liquidity/Remove_TS.ts', filename: './Liquidity/Remove_TS.js' }
    },
    mode: 'production',
    optimization: {
        minimize: false,
        splitChunks: {
            chunks: 'all',
            minSize: 0,
            name: 'Shared_TS'
        }
    },
    devServer: {
        contentBase: ".",
        host: "localhost",
        port: 7213
    },
    module: {
        rules: [
            {
                test: /\.tsx?$/,
                use: 'ts-loader'
                //exclude: /node_modules/
            }
        ]
    },
    resolve: {
        extensions: ['.tsx', '.ts', '.js']
    },
    output: {
        filename: '[name].js',
        path: path.resolve(__dirname, 'wwwroot/js'),
        library: {
            name: 'Planet',
            type: 'umd',
        },
        libraryTarget: 'umd'
    }
};