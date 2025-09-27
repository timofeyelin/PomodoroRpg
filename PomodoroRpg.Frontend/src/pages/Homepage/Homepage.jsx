import React,{useState,useEffect} from "react";

export const HomePage = () => {
  const [level, setLevel] = useState(null);
  const [isLoading, setIsLoading] = useState(true); 
  const [error, setError] = useState(null);
  useEffect(()=>{
    fetch('https://localhost:7190/api/Data/profiles/current/get')
    .then(response => {
        if (!response.ok) {
          throw new Error('Ошибка сети или сервера');
        }
        return response.json();
      }).then(data => {
        setLevel(data.level);
        setIsLoading(false);
      })
      .catch(error => {
        console.error("Не удалось получить данные:", error);
        setError(error.message);
        setIsLoading(false); 
      });
  }, []);
  const renderContent = () => {
    if (isLoading) {
      return <p>Загрузка уровня пользователя...</p>;
    }

    if (error) {
      return <p>Не удалось загрузить данные: {error}</p>;
    }

    return <h1>Ваш уровень: {level}</h1>;
  };
    return (
    <div>
      <h2>Профиль игрока</h2>
      {renderContent()}
    </div>
  );
};