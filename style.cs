/* Reset básico */

*{
    margin:0;
    padding:0;
    box-sizing:border-box;
}

body{
    font-family:'Poppins',sans-serif;
    line-height:1.7;
    color:#333;
}

header{
    display:flex;
    justify-content:space-between;
    align-items:center;
    padding:15px 8%;
    background:#1f6f3f;
    color:white;
    position:sticky;
    top:0;
    z-index:1000;
}

.logo{
    font-weight:700;
    font-size:1.2rem;
}

nav a{
    color:white;
    text-decoration:none;
    margin-left:20px;
}

.hero{
    height:90vh;
    background:
    url("https://images.unsplash.com/photo-1500382017468-9049fed747ef")
    center/cover;
    display:flex;
    align-items:center;
    justify-content:center;
}

.overlay{
    background:rgba(0,0,0,.55);
    padding:40px;
    text-align:center;
    color:white;
    border-radius:20px;
}

.overlay h1{
    font-size:3rem;
}

.btn{
    display:inline-block;
    margin-top:20px;
    padding:12px 24px;
    background:#4CAF50;
    color:white;
    text-decoration:none;
    border-radius:10px;
}

.section{
    padding:80px 10%;
}

.section h2{
    text-align:center;
    margin-bottom:30px;
}

.gray{
    background:#f5f5f5;
}

.cards{
    display:grid;
    grid-template-columns:repeat(auto-fit,minmax(250px,1fr));
    gap:25px;
}

.card{
    background:white;
    padding:25px;
    border-radius:15px;
    box-shadow:0 5px 15px rgba(0,0,0,.08);
    transition:.3s;
}

.card:hover{
    transform:translateY(-8px);
}

.timeline{
    display:flex;
    flex-wrap:wrap;
    justify-content:center;
    gap:20px;
}

.event{
    background:white;
    padding:20px;
    border-radius:12px;
    min-width:140px;
    text-align:center;
}

.event span{
    font-weight:bold;
    color:#1f6f3f;
}

.gallery{
    display:grid;
    grid-template-columns:repeat(auto-fit,minmax(250px,1fr));
    gap:20px;
}

.gallery img{
    width:100%;
    height:250px;
    object-fit:cover;
    border-radius:12px;
}

.creditos{
    text-align:center;
    margin-top:15px;
}

.quiz-box{
    background:white;
    padding:30px;
    border-radius:15px;
}

.quiz-box label{
    display:block;
    margin:10px 0;
}

button{
    margin-top:20px;
    padding:12px 20px;
    border:none;
    background:#1f6f3f;
    color:white;
    border-radius:10px;
    cursor:pointer;
}

#resultado{
    margin-top:20px;
    color:#1f6f3f;
}

.dados,
.refs{
    max-width:800px;
    margin:auto;
}

footer{
    background:#1f6f3f;
    color:white;
    text-align:center;
    padding:25px;
}

/* Animações */

.reveal{
    opacity:0;
    transform:translateY(40px);
    transition:all .8s ease;
}

.reveal.active{
    opacity:1;
    transform:translateY(0);
}

@media(max-width:768px){

    nav{
        display:flex;
        flex-wrap:wrap;
        justify-content:center;
    }

    .overlay h1{
        font-size:2rem;
    }

}