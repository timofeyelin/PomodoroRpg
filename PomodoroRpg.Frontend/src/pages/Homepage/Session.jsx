import {
  Badge,
  Box,
  Button,
  Checkbox,
  Flex,
  Heading,
  HStack,
  Input,
  Separator,
  SimpleGrid,
  Stack,
  Text,
  VStack,
} from '@chakra-ui/react'
import { useCallback, useEffect, useMemo, useState } from 'react'
import { FaPause, FaPlay, FaRedo } from 'react-icons/fa'

const formatTime = (seconds) => {
  const mins = Math.floor(seconds / 60)
  const secs = seconds % 60
  return `${mins.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`
}

const generateTaskId = () =>
  crypto.randomUUID ? crypto.randomUUID() : `task-${Math.random().toString(36).slice(2, 9)}`

const uiText = {
  ready: 'Готовы начать фокус?',
  focusFinished: 'Помодоро завершён — сделайте короткий перерыв',
  breakFinished: 'Перерыв завершён — возвращаемся к фокусу',
  addTaskPlaceholder: 'Например: Подготовить конспект по теме',
}

const achievementText = {
  first: { title: 'Первый помодоро', desc: 'Завершите хотя бы одну фокус-сессию' },
  streak: { title: 'Фокусный темп', desc: '4 завершённых помодоро за день' },
  mentor: { title: 'Учебный прогресс', desc: 'Закончите 3 учебные задачи' },
  long: { title: 'Длинная сессия', desc: 'Фокус 45 минут и более' },
  planner: { title: 'Планировщик', desc: 'Составьте 5 и более задач' },
}

export const Session = ({ onStatsChange }) => {
  const [mode, setMode] = useState('focus')
  const [isRunning, setIsRunning] = useState(false)
  const [focusLength, setFocusLength] = useState(25)
  const [breakLength, setBreakLength] = useState(5)
  const [remaining, setRemaining] = useState(25 * 60)
  const [completedPomodoros, setCompletedPomodoros] = useState(0)
  const [tasks, setTasks] = useState([])
  const [taskInput, setTaskInput] = useState('')
  const [selectedTaskId, setSelectedTaskId] = useState(null)
  const [statusText, setStatusText] = useState(uiText.ready)

  const totalSeconds = mode === 'focus' ? focusLength * 60 : breakLength * 60
  const progress = Math.min(
    100,
    Math.max(0, ((totalSeconds - remaining) / totalSeconds) * 100),
  )

  useEffect(() => {
    if (mode === 'focus' && !isRunning) setRemaining(focusLength * 60)
    if (mode === 'break' && !isRunning) setRemaining(breakLength * 60)
  }, [focusLength, breakLength, mode, isRunning])

  useEffect(() => {
    if (!isRunning) return undefined
    const timer = setInterval(() => {
      setRemaining((prev) => {
        if (prev <= 1) {
          finishCycle()
          const nextMode = mode === 'focus' ? 'break' : 'focus'
          return (nextMode === 'focus' ? focusLength : breakLength) * 60
        }
        return prev - 1
      })
    }, 1000)
    return () => clearInterval(timer)
  }, [isRunning, mode, focusLength, breakLength, finishCycle])

  useEffect(() => {
    onStatsChange?.({
      pomodoros: completedPomodoros,
      focusMinutes: completedPomodoros * focusLength,
      tasksCompleted: tasks.filter((t) => t.done || t.completed > 0).length,
    })
  }, [completedPomodoros, focusLength, tasks, onStatsChange])

  const finishCycle = useCallback(() => {
    if (mode === 'focus') {
      setCompletedPomodoros((prev) => prev + 1)
      setTasks((prev) =>
        !selectedTaskId
          ? prev
          : prev.map((task) =>
              task.id === selectedTaskId
                ? { ...task, completed: task.completed + 1 }
                : task,
            ),
      )
      setStatusText(uiText.focusFinished)
    } else {
      setStatusText(uiText.breakFinished)
    }
    setMode((current) => (current === 'focus' ? 'break' : 'focus'))
  }, [mode, selectedTaskId])

  const handleStartPause = () => {
    setIsRunning((prev) => !prev)
  }

  const handleReset = () => {
    setIsRunning(false)
    setMode('focus')
    setRemaining(focusLength * 60)
  }

  const handleAddTask = () => {
    const title = taskInput.trim()
    if (!title) return
    const newTask = { id: generateTaskId(), title, done: false, completed: 0 }
    setTasks((prev) => [...prev, newTask])
    setTaskInput('')
    setSelectedTaskId((prev) => prev ?? newTask.id)
  }

  const toggleTaskDone = (id) => {
    setTasks((prev) =>
      prev.map((task) =>
        task.id === id ? { ...task, done: !task.done } : task,
      ),
    )
  }

  const activeTask = tasks.find((t) => t.id === selectedTaskId)
  const localLevel = Math.max(1, Math.floor(completedPomodoros / 4) + 1)

  const achievements = useMemo(() => {
    const tasksFinished = tasks.filter((t) => t.done).length
    return [
      {
        id: 'first',
        title: achievementText.first.title,
        desc: achievementText.first.desc,
        unlocked: completedPomodoros >= 1,
      },
      {
        id: 'streak',
        title: achievementText.streak.title,
        desc: achievementText.streak.desc,
        unlocked: completedPomodoros >= 4,
      },
      {
        id: 'mentor',
        title: achievementText.mentor.title,
        desc: achievementText.mentor.desc,
        unlocked: tasksFinished >= 3,
      },
      {
        id: 'long',
        title: achievementText.long.title,
        desc: achievementText.long.desc,
        unlocked: focusLength >= 45,
      },
      {
        id: 'planner',
        title: achievementText.planner.title,
        desc: achievementText.planner.desc,
        unlocked: tasks.length >= 5,
      },
    ]
  }, [completedPomodoros, tasks, focusLength])

  const handleDurationChange = (setter, fallback) => (event) => {
    const next = Math.max(1, Number(event.target.value) || fallback)
    setter(next)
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
      <Stack spacing={6}>
        <Flex justify="space-between" align="center" wrap="wrap" gap={3}>
          <Heading size="md">Помодоро-сессия</Heading>
          <HStack spacing={2}>
            <Badge colorScheme={mode === 'focus' ? 'red' : 'blue'} variant="solid">
              Текущий этап: {mode === 'focus' ? 'Фокус' : 'Перерыв'}
            </Badge>
            <Badge colorScheme="teal" fontSize="0.85rem">
              Локальный уровень: {localLevel}
            </Badge>
          </HStack>
        </Flex>

        <SimpleGrid columns={{ base: 1, md: 2 }} spacing={4}>
          <Box
            p={4}
            rounded="md"
            borderWidth="1px"
            bg="gray.50"
            _dark={{ bg: 'gray.800', borderColor: 'gray.700' }}
          >
            <Stack spacing={4}>
              <Heading size="lg" textAlign="center">
                {formatTime(remaining)}
              </Heading>
              <Box
                bg="gray.200"
                borderRadius="full"
                h="10px"
                _dark={{ bg: 'gray.700' }}
                overflow="hidden"
              >
                <Box
                  h="100%"
                  bg={mode === 'focus' ? 'red.400' : 'blue.400'}
                  width={`${progress}%`}
                  transition="width 0.2s ease"
                />
              </Box>
              <HStack spacing={3} justify="center">
                <Button
                  colorScheme={isRunning ? 'yellow' : 'red'}
                  leftIcon={isRunning ? <FaPause /> : <FaPlay />}
                  onClick={handleStartPause}
                >
                  {isRunning ? 'Пауза' : 'Старт'}
                </Button>
                <Button variant="outline" leftIcon={<FaRedo />} onClick={handleReset}>
                  Сбросить
                </Button>
              </HStack>
              <Text textAlign="center" color="gray.600" _dark={{ color: 'gray.300' }}>
                {statusText}
              </Text>

              <Separator />
              <Text fontWeight="medium">Длительность (мин.)</Text>
              <HStack spacing={3}>
                <Input
                  type="number"
                  min={1}
                  max={180}
                  value={focusLength}
                  onChange={handleDurationChange(setFocusLength, 25)}
                  title="Длительность фокус-сессии"
                />
                <Input
                  type="number"
                  min={1}
                  max={60}
                  value={breakLength}
                  onChange={handleDurationChange(setBreakLength, 5)}
                  title="Длительность перерыва"
                />
              </HStack>
              <Text color="gray.500" fontSize="sm">
                Таймер автоматически чередует фокус и короткие перерывы.
              </Text>
              <Separator />
              <VStack align="stretch" spacing={2}>
                <HStack justify="space-between">
                  <Text>Завершено помодоро</Text>
                  <Badge colorScheme="green">{completedPomodoros}</Badge>
                </HStack>
                <HStack justify="space-between">
                  <Text>Активная задача</Text>
                  <Badge colorScheme={activeTask ? 'purple' : 'gray'}>
                    {activeTask ? activeTask.title : 'не выбрана'}
                  </Badge>
                </HStack>
              </VStack>
            </Stack>
          </Box>

          <Box
            p={4}
            rounded="md"
            borderWidth="1px"
            bg="gray.50"
            _dark={{ bg: 'gray.800', borderColor: 'gray.700' }}
          >
            <Stack spacing={4}>
              <Heading size="sm">Учебные задачи</Heading>
              <HStack>
                <Input
                  placeholder={uiText.addTaskPlaceholder}
                  value={taskInput}
                  onChange={(e) => setTaskInput(e.target.value)}
                />
                <Button colorScheme="teal" onClick={handleAddTask}>
                  Добавить
                </Button>
              </HStack>
              <VStack align="stretch" spacing={3}>
                {tasks.length === 0 && (
                  <Text color="gray.500">Добавьте задачи для учёбы по помодоро</Text>
                )}
                {tasks.map((task) => (
                  <Box
                    key={task.id}
                    p={3}
                    rounded="md"
                    borderWidth="1px"
                    bg={task.id === selectedTaskId ? 'purple.50' : 'transparent'}
                    _dark={{
                      bg: task.id === selectedTaskId ? 'purple.900' : 'transparent',
                      borderColor: 'gray.700',
                    }}
                  >
                    <Flex justify="space-between" align="center" gap={3}>
                      <VStack align="start" spacing={1} flex="1">
                        <Checkbox
                          isChecked={task.done}
                          onChange={() => toggleTaskDone(task.id)}
                        >
                          <Text as={task.done ? 's' : undefined}>{task.title}</Text>
                        </Checkbox>
                        <Badge colorScheme="green">
                          Помодоро на задаче: {task.completed}
                        </Badge>
                      </VStack>
                      <Button
                        size="sm"
                        variant={task.id === selectedTaskId ? 'solid' : 'outline'}
                        colorScheme="purple"
                        onClick={() => setSelectedTaskId(task.id)}
                      >
                        Фокус
                      </Button>
                    </Flex>
                  </Box>
                ))}
              </VStack>
            </Stack>
          </Box>
        </SimpleGrid>

        <Box
          p={4}
          rounded="md"
          borderWidth="1px"
          bg="gray.50"
          _dark={{ bg: 'gray.800', borderColor: 'gray.700' }}
        >
          <Stack spacing={4}>
            <Heading size="sm">Достижения</Heading>
            <SimpleGrid columns={{ base: 1, md: 2 }} spacing={3}>
              {achievements.map((ach) => (
                <HStack
                  key={ach.id}
                  p={3}
                  rounded="md"
                  borderWidth="1px"
                  bg={ach.unlocked ? 'green.50' : 'gray.50'}
                  _dark={{
                    bg: ach.unlocked ? 'green.900' : 'gray.700',
                    borderColor: 'gray.700',
                  }}
                >
                  <Badge colorScheme={ach.unlocked ? 'green' : 'gray'}>
                    {ach.unlocked ? 'Открыто' : 'Заблокировано'}
                  </Badge>
                  <Stack spacing={0}>
                    <Text fontWeight="semibold">{ach.title}</Text>
                    <Text fontSize="sm" color="gray.600" _dark={{ color: 'gray.300' }}>
                      {ach.desc}
                    </Text>
                  </Stack>
                </HStack>
              ))}
            </SimpleGrid>
          </Stack>
        </Box>
      </Stack>
    </Box>
  )
}
