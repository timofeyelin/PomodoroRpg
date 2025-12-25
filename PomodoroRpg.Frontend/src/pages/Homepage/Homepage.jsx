import { Badge, Box, Heading, HStack, SimpleGrid, Spinner, Stack, Text } from '@chakra-ui/react'
import { useEffect, useState } from 'react'

const apiBase = import.meta.env?.VITE_API_BASE ?? 'https://localhost:7190'

export const HomePage = ({
  stats = { pomodoros: 0, focusMinutes: 0, tasksCompleted: 0 },
}) => {
  const [level, setLevel] = useState(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    const controller = new AbortController()
    setIsLoading(true)
    fetch(`${apiBase}/api/Data/profiles/current/get`, {
      signal: controller.signal,
      credentials: 'include',
    })
      .then((response) => {
        if (!response.ok) {
          throw new Error('Ошибка сети или сервера')
        }
        return response.json()
      })
      .then((data) => {
        setLevel(data.level)
        setIsLoading(false)
      })
      .catch((fetchError) => {
        if (fetchError.name === 'AbortError') return
        console.error('Не удалось получить данные:', fetchError)
        setError(fetchError.message)
        setIsLoading(false)
      })

    return () => controller.abort()
  }, [])

  const renderContent = () => {
    if (isLoading) {
      return (
        <HStack spacing={3}>
          <Spinner size="sm" />
          <Text color="gray.500">Загрузка профиля...</Text>
        </HStack>
      )
    }

    if (error) {
      return (
        <Box
          p={3}
          rounded="md"
          borderWidth="1px"
          borderColor="orange.200"
          bg="orange.50"
          _dark={{ bg: 'orange.900', borderColor: 'orange.700' }}
        >
          Не удалось загрузить данные: {error}
        </Box>
      )
    }

    return (
      <HStack spacing={3} align="baseline">
        <Heading size="lg">Ваш уровень: {level}</Heading>
        <Badge colorScheme="purple">Гость</Badge>
      </HStack>
    )
  }

  return (
    <Box
      as="section"
      p={6}
      bg="white"
      rounded="lg"
      shadow="md"
      borderWidth="1px"
      _dark={{ bg: 'gray.800', borderColor: 'gray.700' }}
    >
      <Stack spacing={5}>
        <Heading size="md">Профиль игрока</Heading>
        {renderContent()}
        <SimpleGrid columns={{ base: 1, md: 3 }} spacing={4}>
          <StatCard label="Завершено помодоро" value={stats.pomodoros} />
          <StatCard
            label="Фокус‑минуты"
            value={stats.focusMinutes}
            suffix=" мин"
          />
          <StatCard label="Учебные задачи" value={stats.tasksCompleted} />
        </SimpleGrid>
        <Badge
          alignSelf="flex-start"
          colorScheme="green"
          variant="solid"
          fontSize="0.85rem"
        >
          Прогресс обновляется в реальном времени во время сессий
        </Badge>
      </Stack>
    </Box>
  )
}

const StatCard = ({ label, value, suffix = '' }) => (
  <Box
    p={4}
    rounded="md"
    borderWidth="1px"
    bg="gray.50"
    _dark={{ bg: 'gray.700', borderColor: 'gray.700' }}
  >
    <Text color="gray.600" _dark={{ color: 'gray.300' }} fontSize="sm">
      {label}
    </Text>
    <Heading size="md">
      {value}
      {suffix}
    </Heading>
  </Box>
)
